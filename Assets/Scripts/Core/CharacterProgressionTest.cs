using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public sealed class CharacterProgressionTest : MonoBehaviour
{
    private enum Path { Gun, Melee, Mage }
    private enum Stage { Base, Branch, BranchUpgrade, Passive, FirstCore, SecondCore, Ultimate }

    private struct Card
    {
        internal readonly int Choice;
        internal readonly string Name, Detail;
        internal readonly int Icon;
        internal readonly Texture2D Artwork;

        internal Card(int choice, string name, string detail = "", int icon = -1, Texture2D artwork = null)
        {
            Choice = choice;
            Name = name;
            Detail = detail;
            Icon = icon;
            Artwork = artwork;
        }
    }

    [System.Serializable]
    private struct CardDescription
    {
        public string cardName;
        [TextArea(2, 4)] public string description;
    }

    private struct DamageNumber
    {
        public string Text;
        public Vector3 Origin;
        public float StartedAt;
        public bool Critical;
    }

    [SerializeField] private GameObject gunRoot, meleeRoot, mageRoot;
    [Header("BalancingTest live run")]
    [SerializeField] private bool liveRunMode;
    [SerializeField] private EnemySpawner liveEnemySpawner;
    [SerializeField] private GameManager liveGameManager;
    private MapManager liveMapManager;

    [Header("Mô tả lõi")]
    [SerializeField] private CardDescription[] coreDescriptions;

    [Header("Số sát thương")]
    [SerializeField, Min(.05f)] private float damageNumberLifetime = .7f;
    [SerializeField, Min(0f)] private float damageNumberRise = .85f;
    [SerializeField, Min(8)] private int damageNumberFontSize = 21;
    [SerializeField] private Color damageNumberColor = new Color(1f, .89f, .50f);
    private readonly List<DamageNumber> damageNumbers = new List<DamageNumber>(48);
    private GUIStyle damageNumberStyle;
    private int damageNumberSequence;
    private GunSkillTestArena gun;
    private MeleeController melee;
    private MageCombat mage;
    private MageLoadout mageLoadout;
    private MageUltimate mageUltimate;
    private PlayerHealth mageHealth;
    private MageExperience experience;
    private PracticeTargetMode targetMode;
    private bool targetMenuOpen, targetsMove, sturdyTargets;
    private readonly EnemyHealth[] liveTargets = new EnemyHealth[20];
    private int lastObservedSpawnSuccess = -1, lastObservedDefeated = -1;
    private readonly Queue<int> pendingChoiceLevels = new Queue<int>();
    private Transform liveTargetRoot, meleeTarget;
    private float? resetTargetsAt;
    private Texture2D icons;
    private readonly Dictionary<string, Texture2D> meleeCardIcons = new Dictionary<string, Texture2D>();
    private readonly List<Card> cards = new List<Card>(4);
    private readonly int[] skills = { -1, -1, -1 };
    private readonly string[] skillNames = { "Chưa mở", "Chưa mở", "Chưa mở" };
    private readonly float[] nextCast = new float[3];
    private const float SkillBufferWindow = .16f;
    private int queuedSkill = -1;
    private int rejectedSkill = -1;
    private float rejectedSkillUntil;
    private readonly int[] passiveRanks = new int[4];
    private int statLevels, branchStatLevels, appliedHealthBonus;
    private float lifeStealCarry;
    private const int PracticeContactDamage = 10;
    private static readonly string[] PathNames = { "Súng", "Cận chiến", "Pháp sư" };
    private static readonly string[] MeleeBranches = { "Sát thủ", "Đao sĩ", "Kiếm khí" };
    private int selectedBranch = -1, activeChoiceLevel;
    private Stage stage;
    private readonly List<BalancingRunSave.Pick> runPicks = new List<BalancingRunSave.Pick>();
    private bool restoringCheckpoint;

    internal void CaptureProgress(BalancingRunSave.Entry entry)
    {
        entry.level = experience.Level;
        entry.xp = experience.CurrentExperience;
        entry.character = branchName;
        entry.picks = new List<BalancingRunSave.Pick>(runPicks);
    }

    internal void RestoreProgress(BalancingRunSave.Entry entry)
    {
        restoringCheckpoint = true;
        int pick = 0;
        for (int level = 2; level <= entry.level; level++)
        {
            experience.RestoreProgress(level, 0);
            OnLevelReached(level);
            while (choosing)
            {
                if (pick >= entry.picks.Count)
                {
                    Choose(cards[0]);
                    continue;
                }
                BalancingRunSave.Pick saved = entry.picks[pick++];
                int index = cards.FindIndex(card => saved != null && card.Choice == saved.choice);
                Choose(cards[index >= 0 ? index : 0]);
            }
        }
        experience.RestoreProgress(entry.level, entry.xp);
        restoringCheckpoint = false;
    }
    private Path? chosenPath;
    private bool choosing;
    private bool gameOver;
    private bool ownsPause;
    private float priorScale = 1f, openedAt;
    private string passiveName;
    private string branchName = "Súng cơ bản";
    private GUIStyle title, label, button, small;

    internal float MoveSpeedMultiplier => 1f + CombatBalanceTrialSettings.MovementPerStatLevel * statLevels;
    internal float DamageMultiplier => 1f + CombatBalanceTrialSettings.DamagePerStatLevel * statLevels;
    internal float AttackSpeedMultiplier => 1f;
    internal float CriticalChance => chosenPath == Path.Gun && selectedBranch >= 0
        ? Mathf.Clamp(GameplayProgressionRules.GunCriticalAtSelection +
            GameplayProgressionRules.GunCriticalPerStatLevel * branchStatLevels,
            0f, GameplayProgressionRules.GunCriticalMax) : 0f;
    internal float LifeSteal => chosenPath == Path.Melee && selectedBranch >= 0
        ? Mathf.Clamp(GameplayProgressionRules.MeleeLifeStealAtSelection +
            GameplayProgressionRules.MeleeLifeStealPerStatLevel * branchStatLevels,
            0f, GameplayProgressionRules.MeleeLifeStealMax) : 0f;

    internal int ScaleCoreDamage(int damage) => damage <= 0 ? 0 : Mathf.Max(1, Mathf.CeilToInt(damage * DamageMultiplier));

    internal int ScaleGunDamage(int damage, out bool critical)
    {
        int scaled = ScaleCoreDamage(damage);
        float chance = CriticalChance;
        critical = scaled > 0 && chance > 0f && Random.value < chance;
        return critical
            ? Mathf.CeilToInt(scaled * Mathf.Max(1f, GameplayProgressionRules.GunCriticalDamageMultiplier)) : scaled;
    }

    internal int CollectMeleeHeal(int healthLost)
    {
        float fraction = LifeSteal;
        if (fraction <= 0f || healthLost <= 0) return 0;
        lifeStealCarry += healthLost * fraction;
        int heal = Mathf.FloorToInt(lifeStealCarry);
        lifeStealCarry -= heal;
        return heal;
    }

    internal int PassiveRank(int index) => passiveRanks[index];

    private void Awake()
    {
        if (liveRunMode || gameObject.scene.name == "Gameplay") gameObject.AddComponent<GameplayAudio>();
        gun = gunRoot.GetComponentInChildren<GunSkillTestArena>(true);
        melee = meleeRoot.GetComponentInChildren<MeleeController>(true);
        mage = mageRoot.GetComponentInChildren<MageCombat>(true);
        mageLoadout = mage.GetComponent<MageLoadout>();
        mageUltimate = mage.GetComponent<MageUltimate>();
        mageHealth = mage.GetComponent<PlayerHealth>();
        experience = GetComponent<MageExperience>();
        if (experience == null) experience = gameObject.AddComponent<MageExperience>();
        experience.ConfigureCurve(
            liveRunMode ? GameplayProgressionRules.LiveFirstLevelXp : GameplayProgressionRules.FirstLevelXp,
            liveRunMode ? GameplayProgressionRules.LiveXpIncreasePerLevel : GameplayProgressionRules.XpIncreasePerLevel,
            liveRunMode ? GameplayProgressionRules.MaxLevel : GameplayProgressionRules.PracticeMaxLevel);
        experience.LevelReached += OnLevelReached;
        gun.Integrated = true;
        melee.Integrated = true;
        mage.Integrated = true;
        targetsMove = true;
        icons = Resources.Load<Texture2D>("Magical/MageLevelUpIconsClean");
        gunRoot.SetActive(true);
    }

    private void Start()
    {
        // GunSkillTestArena builds its player and targets in Awake; set the test's
        // default moving-enemy mode only after that setup has completed.
        gun.SetIntegratedCoreStats(this);
        melee.SetIntegratedCoreStats(this);
        mage.SetIntegratedCoreStats(this);
        if (liveRunMode)
        {
            if (liveGameManager != null) liveGameManager.UseProgressionHud = true;
            BindSelectedActor();
            BindLiveEnemies(true);
        }
        else gun.ConfigureIntegratedTargets(targetMode, targetsMove, sturdyTargets);
        ApplyLevelStats(1);
    }

    private void OnEnable()
    {
        EnemyHealth.Defeated += OnPracticeEnemyDied;
        EnemyHealth.DamageApplied += OnPracticeEnemyDamaged;
    }

    private void OnDisable()
    {
        if (liveMapManager != null) liveMapManager.PlayerRelocated -= OnLivePlayerRelocated;
        EnemyHealth.Defeated -= OnPracticeEnemyDied;
        EnemyHealth.DamageApplied -= OnPracticeEnemyDamaged;
        damageNumbers.Clear();
        if (ownsPause || gameOver) Time.timeScale = priorScale;
        ownsPause = false;
        choosing = false;
        gameOver = false;
    }

    private void Update()
    {
        if (gameOver) return;
        if (choosing || (liveRunMode && liveGameManager != null && !liveGameManager.IsPlaying))
        {
            queuedSkill = -1;
            return;
        }
        if (PracticeHealth <= 0)
        {
            if (liveRunMode && liveGameManager != null) return;
            priorScale = Time.timeScale;
            gameOver = true;
            GameplayAudio.Play(this, 7, GameplayAudio.Phase.Hit);
            Time.timeScale = 0f;
            return;
        }
        UpdatePracticeTargets();
        if (!liveRunMode) ApplyPracticeContactDamage();
        if (chosenPath == null || selectedBranch < 0) return;
        var keyboard = Keyboard.current;
        bool pressQ = keyboard?.qKey.wasPressedThisFrame == true;
        bool pressE = keyboard?.eKey.wasPressedThisFrame == true;
        bool pressR = keyboard?.rKey.wasPressedThisFrame == true;
        if (pressQ) RequestSkill(0);
        if (pressE) RequestSkill(1);
        if (pressR) RequestSkill(2);
        if (!pressQ && !pressE && !pressR && queuedSkill >= 0 && !melee.CastingInFreePlay)
        {
            int slot = queuedSkill;
            queuedSkill = -1;
            TryCast(slot);
        }
    }

    private void OnLevelReached(int reachedLevel)
    {
        pendingChoiceLevels.Enqueue(reachedLevel);
        if (!choosing && !gameOver) ShowNextLevelChoice();
    }

    private void ShowNextLevelChoice()
    {
        while (pendingChoiceLevels.Count > 0 && !gameOver)
        {
            activeChoiceLevel = pendingChoiceLevels.Peek();
            ApplyLevelStats(activeChoiceLevel);
            stage = activeChoiceLevel switch
            {
                4 => Stage.Branch,
                15 => Stage.FirstCore,
                28 => Stage.SecondCore,
                40 => Stage.Ultimate,
                _ when chosenPath.HasValue && selectedBranch >= 0 &&
                    GameplayProgressionRules.OffersBranchUpgrade(activeChoiceLevel) => Stage.BranchUpgrade,
                _ => GameplayProgressionRules.OffersPassive(activeChoiceLevel) ? Stage.Passive : Stage.Base
            };
            if (stage != Stage.Base)
            {
                FillCards();
                if (cards.Count > 0)
                {
                    if (!restoringCheckpoint) GameplayAudio.Play(this, 17);
                    targetMenuOpen = false;
                    if (!ownsPause)
                    {
                        priorScale = Time.timeScale;
                        ownsPause = true;
                    }
                    choosing = true;
                    Time.timeScale = 0f;
                    return;
                }
            }
            pendingChoiceLevels.Dequeue();
        }
        if (ownsPause) Time.timeScale = priorScale;
        ownsPause = false;
    }

    private void FinishLevelChoice()
    {
        cards.Clear();
        pendingChoiceLevels.Dequeue();
        if (!restoringCheckpoint && stage is (Stage.FirstCore or Stage.SecondCore or Stage.Ultimate)) GameplayAudio.Play(this, 19);
        choosing = false;
        ShowNextLevelChoice();
    }

    private void ApplyLevelStats(int level)
    {
        if (!GameplayProgressionRules.GivesStats(level)) return;
        statLevels++;
        if (level > 4 && selectedBranch >= 0) branchStatLevels++;
        RefreshLevelStats();
    }

    private void RefreshLevelStats()
    {
        if (chosenPath == null || chosenPath == Path.Gun) gun.SetIntegratedCoreStats(this);
        else if (chosenPath == Path.Mage) mage.SetIntegratedCoreStats(this);

        int baseHealth = PracticeMaximumHealth - appliedHealthBonus;
        int targetBonus = Mathf.RoundToInt(baseHealth * CombatBalanceTrialSettings.HealthPerStatLevel * statLevels);
        int gained = targetBonus - appliedHealthBonus;
        if (gained > 0 && PracticeHealth > 0)
        {
            switch (chosenPath)
            {
                case Path.Melee: melee.AddIntegratedBonusHealth(gained); break;
                case Path.Mage: mageHealth.IncreaseMaximumHealthAndHeal(gained); break;
                default: gun.AddIntegratedBonusHealth(gained); break;
            }
            appliedHealthBonus = targetBonus;
        }

        float bonusXp = chosenPath == Path.Mage && selectedBranch >= 0
            ? GameplayProgressionRules.MageBonusXpAtSelection + GameplayProgressionRules.MageBonusXpPerStatLevel * branchStatLevels
            : 0f;
        experience.SetExperienceMultiplier(1f + bonusXp);
    }

    private GameObject ActiveCharacterRoot => chosenPath switch
    {
        Path.Melee => meleeRoot,
        Path.Mage => mageRoot,
        _ => gunRoot
    };

    private bool IsActivePracticeEnemy(EnemyHealth enemy)
    {
        if (liveRunMode) return liveEnemySpawner != null && liveEnemySpawner.OwnsEnemy(enemy);
        if (enemy == null || enemy.gameObject.scene != gameObject.scene ||
            !enemy.gameObject.activeInHierarchy || !enemy.transform.IsChildOf(ActiveCharacterRoot.transform))
            return false;
        EnemyHealth[] roster = chosenPath == null || chosenPath == Path.Gun ? gun.IntegratedTargets : liveTargets;
        return System.Array.IndexOf(roster, enemy) >= 0;
    }

    private void OnPracticeEnemyDied(EnemyHealth enemy)
    {
        if (gameOver || experience.Level >= experience.LevelLimit ||
            (!liveRunMode && targetMode != PracticeTargetMode.Dummies) || !IsActivePracticeEnemy(enemy)) return;
        int reward = enemy.ExperienceReward >= 0 ? enemy.ExperienceReward
            : Mathf.CeilToInt(enemy.MaxHealth * GameplayProgressionRules.XpPerEnemyHp);
        if (reward <= 0) return;
        experience.AddExperience(reward);
        GameplayAudio.Play(this, 15);
    }

    private void OnPracticeEnemyDamaged(EnemyHealth enemy, int damage, bool critical)
    {
        if (!IsActivePracticeEnemy(enemy)) return;
        var view = enemy.GetComponentInChildren<SpriteRenderer>();
        Vector3 origin = view != null ? view.bounds.center : enemy.transform.position;
        origin.y = view != null ? view.bounds.max.y + .12f : origin.y + .45f;
        origin.x += ((damageNumberSequence++ % 5) - 2) * .14f;
        if (damageNumbers.Count == 48) damageNumbers.RemoveAt(0);
        damageNumbers.Add(new DamageNumber
        {
            Text = damage.ToString(), Origin = origin, StartedAt = Time.time, Critical = critical
        });
    }

    private void DrawDamageNumbers()
    {
        if (Event.current.type != EventType.Repaint || damageNumbers.Count == 0) return;
        Camera camera = ActiveCharacterRoot.GetComponentInChildren<Camera>();
        if (camera == null) return;
        damageNumberStyle ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
        damageNumberStyle.fontSize = damageNumberFontSize;
        for (int i = damageNumbers.Count - 1; i >= 0; i--)
        {
            DamageNumber number = damageNumbers[i];
            float progress = (Time.time - number.StartedAt) / Mathf.Max(.05f, damageNumberLifetime);
            if (progress >= 1f)
            {
                damageNumbers.RemoveAt(i);
                continue;
            }
            Vector3 screen = camera.WorldToScreenPoint(number.Origin + Vector3.up * (progress * damageNumberRise));
            if (screen.z <= 0f || !camera.pixelRect.Contains(screen)) continue;
            float opacity = Mathf.Clamp01((1f - progress) * 3f);
            var rect = new Rect(screen.x - 45f, Screen.height - screen.y - 18f, 90f, 36f);
            damageNumberStyle.normal.textColor = new Color(0f, 0f, 0f, opacity);
            GUI.Label(new Rect(rect.x + 1f, rect.y + 2f, rect.width, rect.height), number.Text, damageNumberStyle);
            Color color = number.Critical ? new Color(1f, .62f, .24f) : damageNumberColor;
            color.a *= opacity;
            damageNumberStyle.normal.textColor = color;
            GUI.Label(rect, number.Text, damageNumberStyle);

            if (number.Critical)
            {
                float textWidth = damageNumberStyle.CalcSize(new GUIContent(number.Text)).x;
                var iconCenter = new Vector2(rect.center.x + textWidth * .5f + 7f, rect.center.y);
                Matrix4x4 previousMatrix = GUI.matrix;
                GUIUtility.RotateAroundPivot(45f, iconCenter);
                Fill(new Rect(iconCenter.x - 3.5f, iconCenter.y - 3.5f, 7f, 7f), color);
                GUI.matrix = previousMatrix;
            }
        }
    }

    private void OnDestroy()
    {
        if (experience != null) experience.LevelReached -= OnLevelReached;
        if (ownsPause) Time.timeScale = priorScale;
    }

    private bool UsesGunTargets => selectedBranch < 0 || chosenPath == Path.Gun;
    private int PracticeHealth => chosenPath switch
    {
        Path.Gun => gun.IntegratedHealth,
        Path.Melee => melee.IntegratedHealth,
        Path.Mage => mageHealth.CurrentHealth,
        _ => gun.IntegratedHealth
    };
    private int PracticeMaximumHealth => chosenPath switch
    {
        Path.Gun => gun.IntegratedMaximumHealth,
        Path.Melee => melee.IntegratedMaximumHealth,
        Path.Mage => mageHealth.MaxHealth,
        _ => gun.IntegratedMaximumHealth
    };

    private void UpdatePracticeTargets()
    {
        if (liveRunMode)
        {
            BindLiveEnemies(false);
            return;
        }
        if (UsesGunTargets || liveTargetRoot == null) return;
        if (chosenPath == Path.Melee) meleeTarget.position = melee.IntegratedGround;
        if (PracticeHealth > 0)
        {
            foreach (EnemyHealth target in liveTargets)
                if (target != null && target.CurrentHealth > 0) return;
        }
        resetTargetsAt ??= Time.time + .75f;
        if (Time.time >= resetTargetsAt.Value) ResetPracticeTargets();
    }

    private void ResetPracticeTargets()
    {
        damageNumbers.Clear();
        resetTargetsAt = null;
        if (liveRunMode)
        {
            BindLiveEnemies(true);
            return;
        }
        if (UsesGunTargets)
        {
            gun.ConfigureIntegratedTargets(targetMode, targetsMove, sturdyTargets);
            return;
        }

        if (liveTargetRoot == null)
            liveTargetRoot = new GameObject("Quái tập chung").transform;
        liveTargetRoot.SetParent(chosenPath == Path.Melee ? meleeRoot.transform : mageRoot.transform, false);
        foreach (Transform child in liveTargetRoot)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
        Transform target;
        if (chosenPath == Path.Melee)
        {
            if (meleeTarget == null)
            {
                meleeTarget = new GameObject("Điểm va chạm Cận chiến").transform;
                meleeTarget.SetParent(meleeRoot.transform, false);
            }
            meleeTarget.position = melee.IntegratedGround;
            target = meleeTarget;
            if (PracticeHealth <= 0) melee.RestoreIntegratedHealth();
        }
        else
        {
            target = mage.transform;
            if (PracticeHealth <= 0) mageHealth.RestoreFullHealth();
        }
        gun.SpawnPracticeEnemies(liveTargets, liveTargetRoot, target, (Vector2)target.position + Vector2.right * 2.65f,
            targetMode, targetsMove, sturdyTargets, chosenPath == Path.Mage,
            () => PracticeHealth > 0, ReceiveIntegratedAttack);
        if (chosenPath == Path.Melee) melee.SetIntegratedTargets(liveTargets);
    }

    private void BindSelectedActor()
    {
        if (!liveRunMode || liveEnemySpawner == null || liveGameManager == null) return;

        Transform actor = null;
        PlayerHealth health = null;
        Camera camera = null;
        switch (chosenPath)
        {
            case Path.Melee:
                actor = melee.IntegratedPlayerTransform;
                health = melee.EnableLivePlayerHealth();
                camera = melee.IntegratedCamera;
                break;
            case Path.Mage:
                actor = mage.transform;
                health = mageHealth;
                camera = mageRoot.GetComponentInChildren<Camera>(true);
                if (camera == null) camera = Camera.main;
                if (mage.TryGetComponent(out MageAim mageAim)) mageAim.BindGameplayCamera(camera);
                break;
            default:
                actor = gun.IntegratedPlayerTransform;
                health = gun.IntegratedPlayerHealth;
                camera = gun.IntegratedCamera;
                break;
        }

        if (actor == null || health == null)
        {
            Debug.LogError("Live character selection could not bind the selected actor's Transform and PlayerHealth.", this);
            return;
        }

        health.ModifyCombatDamage = chosenPath switch
        {
            Path.Melee => melee.ModifyLiveCombatDamage,
            Path.Mage => null,
            _ => gun.ModifyLiveCombatDamage
        };
        actor.gameObject.tag = "Player";
        liveMapManager ??= Object.FindFirstObjectByType<MapManager>();
        if (liveMapManager != null)
        {
            liveMapManager.PlayerRelocated -= OnLivePlayerRelocated;
            liveMapManager.PlayerRelocated += OnLivePlayerRelocated;
            liveMapManager.BindPlayerActor(actor, health, camera);
        }
        liveGameManager.BindPlayerHealth(health);
        liveEnemySpawner.BindPlayerActor(actor, camera);
        BindLiveEnemies(true);
    }

    private void OnLivePlayerRelocated(Vector3 position)
    {
        queuedSkill = rejectedSkill = -1;
        if (chosenPath == Path.Melee && melee != null)
            melee.SetIntegratedMapPosition(position);
        BindLiveEnemies(true);
    }

    private void BindLiveEnemies(bool force)
    {
        if (!liveRunMode || liveEnemySpawner == null) return;
        if (!force && lastObservedSpawnSuccess == liveEnemySpawner.SpawnSuccesses &&
            lastObservedDefeated == liveEnemySpawner.DefeatedCount) return;

        lastObservedSpawnSuccess = liveEnemySpawner.SpawnSuccesses;
        lastObservedDefeated = liveEnemySpawner.DefeatedCount;
        EnemyHealth[] spawnedEnemies = liveEnemySpawner.GetOwnedEnemies();
        foreach (EnemyHealth enemy in spawnedEnemies)
        {
            if (enemy == null || enemy.CurrentHealth <= 0 || !enemy.TryGetComponent<Rigidbody2D>(out _)) continue;
            if (!enemy.TryGetComponent<GunSkillTargetEffects>(out var status))
                status = enemy.gameObject.AddComponent<GunSkillTargetEffects>();
            status.LiveRun = true;
            status.IgnorePush = enemy.TryGetComponent<MageBossMarker>(out _);
        }

        if (chosenPath == Path.Melee) melee.BindIntegratedTargets(spawnedEnemies, preserveCombat: true);
        else if (chosenPath == null || chosenPath == Path.Gun) gun.BindLiveEnemyTargets(spawnedEnemies);
    }

    private void ReceiveIntegratedAttack(Vector2 source, int damage)
    {
        if (chosenPath == Path.Melee) melee.ReceiveIntegratedHit(source, damage);
        else mageHealth.TakeDamage(damage);
    }

    private void ApplyPracticeContactDamage()
    {
        if (chosenPath == null || targetMode == PracticeTargetMode.AttackingBoss || PracticeHealth <= 0)
            return;

        Bounds playerBounds = chosenPath switch
        {
            Path.Gun => gun.IntegratedPlayerBounds,
            Path.Melee => melee.IntegratedActorBounds,
            Path.Mage => GetMageBounds(),
            _ => default
        };

        EnemyHealth[] contactTargets = chosenPath == Path.Gun ? gun.IntegratedTargets : liveTargets;
        foreach (EnemyHealth enemy in contactTargets)
        {
            if (enemy == null || enemy.CurrentHealth <= 0 || !enemy.gameObject.activeInHierarchy) continue;
            Collider2D enemyCollider = enemy.GetComponent<Collider2D>();
            if (enemyCollider == null || !enemyCollider.enabled || !OverlapsIn2D(playerBounds, enemyCollider.bounds)) continue;

            Vector2 source = enemy.transform.position;
            switch (chosenPath)
            {
                case Path.Gun:
                    if (gun.IntegratedPlayerHealth != null)
                        gun.IntegratedPlayerHealth.TakeDamage(PracticeContactDamage);
                    break;
                case Path.Melee:
                    melee.ReceiveIntegratedHit(source, PracticeContactDamage);
                    break;
                case Path.Mage:
                    mageHealth.TakeDamage(PracticeContactDamage);
                    break;
            }
            return;
        }
    }

    private Bounds GetMageBounds()
    {
        Collider2D collider = mage.GetComponent<Collider2D>();
        return collider != null
            ? collider.bounds
            : new Bounds(mage.transform.position, Vector3.one * 0.5f);
    }

    private static bool OverlapsIn2D(Bounds first, Bounds second) =>
        Mathf.Abs(first.center.x - second.center.x) <= first.extents.x + second.extents.x &&
        Mathf.Abs(first.center.y - second.center.y) <= first.extents.y + second.extents.y;

    private void RequestSkill(int slot)
    {
        queuedSkill = -1;
        rejectedSkill = -1;
        if (liveRunMode && skills[slot] >= 0 && chosenPath == Path.Melee &&
            melee.CastingInFreePlay && melee.IntegratedCastRemaining <= SkillBufferWindow &&
            nextCast[slot] <= Time.time + melee.IntegratedCastRemaining)
        {
            queuedSkill = slot;
            return;
        }

        if (!TryCast(slot) && liveRunMode && chosenPath == Path.Gun &&
            skills[slot] >= 0 && Time.time >= nextCast[slot] && gun.IntegratedCastMissingTarget)
        {
            rejectedSkill = slot;
            rejectedSkillUntil = Time.time + 1.15f;
        }
    }

    private bool TryCast(int slot)
    {
        if (choosing || skills[slot] < 0 || Time.time < nextCast[slot]) return false;
        int choice = skills[slot];
        bool fired;
        switch (chosenPath)
        {
            case Path.Gun:
                fired = gun.UseIntegratedSkill(slot, choice);
                if (fired && slot != 2)
                    nextCast[slot] = Time.time + (slot == 0 ? GameplayProgressionRules.GunCoreOneCooldown : GameplayProgressionRules.GunCoreTwoCooldown);
                return fired;
            case Path.Melee:
                fired = melee.UseIntegratedSkill(slot, choice);
                if (fired)
                    nextCast[slot] = Time.time + (slot == 2 ? GameplayProgressionRules.MeleeUltimateCooldown :
                        slot == 0 ? GameplayProgressionRules.MeleeCoreOneCooldown : GameplayProgressionRules.MeleeCoreTwoCooldown);
                return fired;
            case Path.Mage:
                return slot == 2 ? mageUltimate.TryCast() : mage.UseIntegratedStarter(choice);
            default:
                return false;
        }
    }

    private void Choose(Card card)
    {
        if (!choosing) return;
        if (!restoringCheckpoint) GameplayAudio.Play(this, 18);
        if (liveRunMode) runPicks.Add(new BalancingRunSave.Pick { choice = card.Choice, name = card.Name });
        int choice = card.Choice;
        switch (stage)
        {
            case Stage.Branch:
                if (chosenPath == null)
                {
                    damageNumbers.Clear();
                    chosenPath = (Path)choice;
                    if (chosenPath != Path.Gun) appliedHealthBonus = 0;
                    ActivatePath();
                    FillCards();
                    return;
                }
                damageNumbers.Clear();
                selectedBranch = choice;
                branchName = card.Name;
                ActivateBranch(choice);
                RefreshLevelStats();
                break;
            case Stage.BranchUpgrade:
                switch (chosenPath)
                {
                    case Path.Gun: gun.UpgradeIntegratedBranch(choice); break;
                    case Path.Melee: melee.UpgradeIntegratedBranch(choice); break;
                    case Path.Mage: mageLoadout.SetIntegratedTier(choice, mageLoadout.GetTier(choice) + 1); break;
                }
                break;
            case Stage.Passive:
                int rank = ++passiveRanks[choice];
                if (chosenPath == Path.Gun)
                {
                    gun.SetIntegratedPassive(choice, rank);
                    var names = new List<string>(GunSkillTestArena.PassiveCount);
                    for (int i = 0; i < GunSkillTestArena.PassiveCount; i++)
                        if (passiveRanks[i] > 0)
                            names.Add($"{GunSkillTestArena.PassiveChoice(i)} ({passiveRanks[i]})");
                    passiveName = string.Join(" · ", names);
                }
                else
                {
                    passiveName = $"{card.Name} · bậc {rank}";
                    if (chosenPath == Path.Melee) melee.SetIntegratedPassive(choice);
                    else mageLoadout.SetCore(choice, true);
                }
                break;
            case Stage.FirstCore:
            case Stage.SecondCore:
            case Stage.Ultimate:
                int slot = (int)stage - (int)Stage.FirstCore;
                skills[slot] = choice;
                skillNames[slot] = card.Name;
                if (stage == Stage.Ultimate && chosenPath == Path.Mage)
                    mageLoadout.SelectUltimate((MageUltimateKind)choice);
                break;
        }
        FinishLevelChoice();
    }

    private void ActivateBranch(int choice)
    {
        switch (chosenPath)
        {
            case Path.Gun:
                gun.SetIntegratedBranch(choice);
                break;
            case Path.Melee:
                melee.ConfigureIntegratedBranch(choice);
                gunRoot.SetActive(false);
                meleeRoot.SetActive(true);
                ResetPracticeTargets();
                break;
            case Path.Mage:
                mageLoadout.SelectElement((MageElement)choice);
                for (int i = 0; i < 4; i++) mageLoadout.SetCore(i, false);
                for (int i = 0; i < 3; i++) mageLoadout.SetTier(i, 0);
                gunRoot.SetActive(false);
                mageRoot.SetActive(true);
                ResetPracticeTargets();
                break;
        }
        if (liveRunMode) BindSelectedActor();
    }

    private void ActivatePath()
    {
        targetsMove = true;
        gunRoot.SetActive(chosenPath == Path.Gun);
        meleeRoot.SetActive(chosenPath == Path.Melee);
        mageRoot.SetActive(chosenPath == Path.Mage);

        switch (chosenPath)
        {
            case Path.Gun:
                gun.SetIntegratedBranch(0);
                ResetPracticeTargets();
                break;
            case Path.Melee:
                melee.ConfigureIntegratedBranch(0);
                ResetPracticeTargets();
                break;
            case Path.Mage:
                mageLoadout.SelectElement(MageElement.Fire);
                for (int i = 0; i < 4; i++) mageLoadout.SetCore(i, false);
                for (int i = 0; i < 3; i++) mageLoadout.SetTier(i, 0);
                ResetPracticeTargets();
                break;
        }
        if (liveRunMode) BindSelectedActor();
    }

    private void FillCards()
    {
        openedAt = Time.unscaledTime;
        cards.Clear();
        if (chosenPath == null)
        {
            for (int i = 0; i < PathNames.Length; i++) cards.Add(new Card(i, PathNames[i]));
            return;
        }
        if (stage == Stage.BranchUpgrade) FillBranchUpgradeCards();
        else switch (chosenPath.Value)
        {
            case Path.Gun: FillGunCards(); break;
            case Path.Melee: FillMeleeCards(); break;
            case Path.Mage: FillMageCards(); break;
        }
        if (!restoringCheckpoint && stage != Stage.Branch) LimitCoreOffers();
        for (int i = 0; i < cards.Count; i++)
        {
            Card card = cards[i];
            string detail = card.Detail;
            if (coreDescriptions != null)
                foreach (CardDescription entry in coreDescriptions)
                {
                    if (entry.cardName != card.Name || string.IsNullOrWhiteSpace(entry.description)) continue;
                    detail = entry.description;
                    break;
                }
            if (stage == Stage.Passive)
                detail = $"Bậc {passiveRanks[card.Choice] + 1}\n{detail}";
            cards[i] = new Card(card.Choice, card.Name, detail, card.Icon, card.Artwork);
        }
    }

    private void LimitCoreOffers()
    {
        const int offerCount = 3;
        if (cards.Count <= offerCount) return;

        // Partial shuffle keeps each card unique during this choice.
        for (int i = 0; i < offerCount; i++)
        {
            int other = Random.Range(i, cards.Count);
            (cards[i], cards[other]) = (cards[other], cards[i]);
        }

        cards.RemoveRange(offerCount, cards.Count - offerCount);
    }

    private void FillBranchUpgradeCards()
    {
        const int maxRank = GameplayProgressionRules.MaxBranchUpgradeRank;
        for (int i = 0; i < 3; i++)
        {
            int rank = chosenPath switch
            {
                Path.Gun => gun.BranchUpgradeRank(i),
                Path.Melee => melee.BranchUpgradeRank(i),
                _ => mageLoadout.GetTier(i)
            };
            if (rank >= maxRank) continue;

            string name = chosenPath switch
            {
                Path.Gun => GunSkillTestArena.BranchUpgradeName(selectedBranch, i),
                Path.Melee => MeleeController.BranchUpgradeName(i),
                _ => MageLevelProgression.TierNames[selectedBranch][i]
            };
            string effect = chosenPath switch
            {
                Path.Melee => MeleeController.BranchUpgradeDescription(i),
                Path.Mage => MageLevelProgression.IntegratedTierDescriptions[selectedBranch][i],
                _ => ""
            };
            int icon = chosenPath == Path.Mage ? MageLevelProgression.TierIcons[selectedBranch][i] : -1;
            cards.Add(new Card(i, name, $"Bậc {rank} → {rank + 1}/{maxRank}\n{effect}", icon));
        }
    }

    private void FillGunCards()
    {
        switch (stage)
        {
            case Stage.Branch: AddCards(3, GunSkillTestArena.BranchChoice); break;
            case Stage.Passive:
                int ricochetChoice = GunSkillTestArena.RicochetChoice;
                int piercingChoice = GunSkillTestArena.PiercingChoice;
                int ricochetRank = PassiveRank(ricochetChoice) + 1;
                float piercingFraction = GameplayProgressionRules.GunPiercingDamageFraction(PassiveRank(piercingChoice) + 1);
                int scatterChoice = GunSkillTestArena.DeathScatterChoice;
                int fragments = GameplayProgressionRules.GunScatterBaseFragments + PassiveRank(scatterChoice);
                cards.Add(new Card(ricochetChoice, GunSkillTestArena.PassiveChoice(ricochetChoice), $"Nảy sang tối đa {ricochetRank} quái khác."));
                cards.Add(new Card(piercingChoice, GunSkillTestArena.PassiveChoice(piercingChoice), $"Từ quái thứ hai, mỗi quái nhận {piercingFraction:P1} sát thương."));
                cards.Add(new Card(scatterChoice, GunSkillTestArena.PassiveChoice(scatterChoice),
                    $"Mỗi quái chết bung ra {fragments} viên. Dùng cùng bị động khác."));
                break;
            case Stage.FirstCore: AddCards(3, i => GunSkillTestArena.FirstCoreChoice(selectedBranch, i)); break;
            case Stage.SecondCore: AddCards(2, i => GunSkillTestArena.SecondCoreChoice(selectedBranch, i)); break;
            case Stage.Ultimate: AddCards(4, GunSkillTestArena.UltimateChoice); break;
        }
    }

    private void FillMeleeCards()
    {
        if (stage == Stage.Branch)
        {
            for (int i = 0; i < MeleeBranches.Length; i++) AddMeleeCard(i, MeleeBranches[i]);
            return;
        }
        int slot = stage == Stage.Passive ? -1 : (int)stage - (int)Stage.FirstCore;
        for (int i = 0; i < 3; i++)
        {
            string namedSlot = melee.IntegratedSkillDisplayName(slot, i);
            AddMeleeCard(i, namedSlot[(namedSlot.IndexOf('·') + 1)..].Trim());
        }
    }

    private void AddMeleeCard(int choice, string name)
    {
        string key = name.Normalize();
        if (!meleeCardIcons.TryGetValue(key, out Texture2D artwork))
        {
            artwork = Resources.Load<Texture2D>("MeleeSelectionIcons/" + key);
            meleeCardIcons.Add(key, artwork);
        }
        cards.Add(new Card(choice, name, artwork: artwork));
    }

    private void FillMageCards()
    {
        if (stage == Stage.Branch)
        {
            AddCards(4, i => MageLevelProgression.ElementNames[i], 4);
            return;
        }
        if (stage == Stage.Passive)
        {
            for (int i = 0; i < 4; i++)
            {
                cards.Add(new Card(i, MageLevelProgression.CoreNames[selectedBranch][i],
                    MageLevelProgression.CoreDescriptions[selectedBranch][i], 12 + selectedBranch * 4 + i));
            }
            return;
        }
        if (stage == Stage.Ultimate)
        {
            AddCards(3, i => MageLevelProgression.UltimateNames[i], 28);
            return;
        }
        for (int i = 0; i < 3; i++)
        {
            if (stage == Stage.SecondCore && skills[0] == i) continue;
            cards.Add(new Card(i, MageLevelProgression.StarterNames[i], icon: i));
        }
    }

    private void AddCards(int count, System.Func<int, string> name, int firstIcon = -1)
    {
        for (int i = 0; i < count; i++) cards.Add(new Card(i, name(i), icon: firstIcon < 0 ? -1 : firstIcon + i));
    }

    private string SkillStatus(int slot)
    {
        int choice = skills[slot];
        if (choice < 0) return skillNames[slot];
        if (queuedSkill == slot) return $"{skillNames[slot]} · Đã nhận lệnh";
        if (rejectedSkill == slot && Time.time < rejectedSkillUntil)
            return $"{skillNames[slot]} · Nhắm vào địch";
        if (chosenPath == Path.Gun && slot == 2)
            return $"{skillNames[slot]} · {gun.IntegratedUltimateStatus(choice)}";
        if (chosenPath == Path.Mage && slot == 2 && mageUltimate.IsChargingOrb)
            return $"{skillNames[slot]} · R để phóng";
        float remaining = chosenPath == Path.Mage
            ? (slot == 2 ? mageUltimate.Remaining : mage.IntegratedStarterRemaining(choice))
            : Mathf.Max(0f, nextCast[slot] - Time.time);
        if (liveRunMode && remaining <= 0f && chosenPath == Path.Melee && melee.CastingInFreePlay)
            return $"{skillNames[slot]} · Đang thi triển";
        return $"{skillNames[slot]} · {(remaining > 0f ? $"{remaining:0.0}s" : "Sẵn sàng")}";
    }

    private void OnGUI()
    {
        if (liveRunMode && liveGameManager != null && liveGameManager.MinigameOpen) return;
        if (liveRunMode && liveGameManager != null &&
            liveGameManager.State is GameManager.GameState.MapClear or GameManager.GameState.Victory or GameManager.GameState.GameOver) return;
        title ??= Style(GUI.skin.label, 24, FontStyle.Bold);
        label ??= Style(GUI.skin.label, 15, FontStyle.Normal);
        button ??= Style(GUI.skin.button, 14, FontStyle.Bold);
        small ??= new GUIStyle(GUI.skin.box) { alignment = TextAnchor.UpperLeft, fontSize = 13 };
        if (gameOver)
        {
            if (liveRunMode) return;
            Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(.01f, .02f, .06f, .86f));
            GUI.Box(new Rect(Screen.width / 2f - 180f, Screen.height / 2f - 66f, 360f, 132f), "GAME OVER", title);
            if (GUI.Button(new Rect(Screen.width / 2f - 90f, Screen.height / 2f + 20f, 180f, 34f), "Chơi lại", button))
                ReloadGameplay();
            return;
        }
        DrawDamageNumbers();
        if (choosing)
        {
            DrawCards();
#if UNITY_EDITOR
            DrawEditorResetButton();
#endif
            return;
        }
        string health = $" · HP {PracticeHealth}/{PracticeMaximumHealth}";
        string branchStat = chosenPath switch
        {
            Path.Gun => $" · Chí mạng {CriticalChance:P0}",
            Path.Melee => $" · Hút máu {LifeSteal:P0}",
            _ => ""
        };
        string xp = experience.Level >= experience.LevelLimit
            ? $"Cấp {experience.Level} · Tối đa"
            : $"Cấp {experience.Level} · EXP {experience.CurrentExperience}/{experience.ExperienceToNextLevel}" +
              (experience.ExperienceMultiplier > 1f ? $" · ×{experience.ExperienceMultiplier:0.##}" : "");
        string runStatus = liveRunMode && liveGameManager != null ? liveGameManager.RunStatusText + "\n" : "";
        float hudHeight = liveRunMode ? 142f : 126f;
        var hud = new Rect(10, 10, Mathf.Min(Screen.width - 20, 340), hudHeight);
        if (liveRunMode) Fill(hud, new Color(.06f, .08f, .13f, .92f));
        GUI.Box(hud,
            $"{runStatus}{xp}\n{branchName}{health}{branchStat}\nBị động: {passiveName ?? "Chưa mở"}\nQ: {SkillStatus(0)}\nE: {SkillStatus(1)}\nR: {SkillStatus(2)}", small);
        if (chosenPath == Path.Melee)
            GUI.Label(new Rect(10, hud.yMax + 2f, 340, 24), "WASD di chuyển · Tự đánh trong tầm · Chuột ngắm kỹ năng");
        else if (liveRunMode && chosenPath == null && experience.Level < 4)
            GUI.Box(new Rect(10, hud.yMax + 2f, hud.width, 24), "WASD để né · Rê chuột để ngắm · Tự bắn");
        if (!liveRunMode && GUI.Button(new Rect(Screen.width - 158, 49, 148, 34), "Chơi lại"))
        {
            ReloadGameplay();
            return;
        }
        if (!liveRunMode) DrawTargetMenu();
#if UNITY_EDITOR
        if (!DrawEditorResetButton())
        {
            DrawEditorExperienceControls();
            DrawEditorBossButtons();
        }
#endif
    }

#if UNITY_EDITOR
    private void DrawEditorBossButtons()
    {
        if (!liveRunMode || liveGameManager == null || !liveGameManager.IsPlaying) return;

        float y = Screen.height - 70f;
        if (GUI.Button(new Rect(10, y, 112, 28), "Skeleton")) JumpToEditorBoss(1);
        if (GUI.Button(new Rect(128, y, 112, 28), "Lava Golem")) JumpToEditorBoss(2);
        if (GUI.Button(new Rect(246, y, 112, 28), "Yeti")) JumpToEditorBoss(3);
    }

    private void JumpToEditorBoss(int mapIndex)
    {
        var waves = Object.FindFirstObjectByType<WaveManager>();
        if (waves != null && waves.gameObject.scene == gameObject.scene) waves.JumpToBossForTest(mapIndex);
    }

    private bool DrawEditorResetButton()
    {
        if (!liveRunMode || !GUI.Button(new Rect(336, Screen.height - 36f, 82, 28), "Reset"))
            return false;

        ReloadGameplay();
        return true;
    }

    private void DrawEditorExperienceControls()
    {
        float y = Screen.height - 36f;
        if (GUI.Button(new Rect(10, y, 82, 28), "+1 EXP")) experience.AddExperience(1);
        if (GUI.Button(new Rect(98, y, 104, 28), "Đủ ngưỡng"))
        {
            int needed = experience.ExperienceToNextLevel - experience.CurrentExperience;
            if (needed > 0) experience.AddExperience(BaseAmountForAward(needed));
        }
        if (GUI.Button(new Rect(208, y, 122, 28), "Dư 3 cấp"))
        {
            int needed = 0;
            int level = experience.Level;
            int carry = experience.CurrentExperience;
            for (int i = 0; i < 3 && level < experience.LevelLimit; i++, level++)
            {
                needed += experience.RequiredExperienceForLevel(level) - carry;
                carry = 0;
            }
            if (needed > 0) experience.AddExperience(BaseAmountForAward(needed + 2));
        }
    }

    private int BaseAmountForAward(int actualExperience)
    {
        for (int amount = 1; amount < 100000; amount++)
            if (Mathf.Max(1, Mathf.RoundToInt(amount * experience.ExperienceMultiplier)) == actualExperience)
                return amount;
        for (int amount = 1; amount < 100000; amount++)
            if (Mathf.Max(1, Mathf.RoundToInt(amount * experience.ExperienceMultiplier)) > actualExperience)
                return amount;
        return actualExperience;
    }
#endif

    private void ReloadGameplay()
    {
#if UNITY_EDITOR
        UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(
            gameObject.scene.path, new LoadSceneParameters(LoadSceneMode.Single));
#else
        SceneManager.LoadScene(gameObject.scene.path);
#endif
    }

    private void DrawTargetMenu()
    {
        const float width = 222f;
        float left = Screen.width - width - 10f;
        if (GUI.Button(new Rect(left, 88, width, 34), targetMenuOpen ? "Đóng menu quái" : "Chọn quái tập"))
            targetMenuOpen = !targetMenuOpen;
        if (!targetMenuOpen) return;
        Fill(new Rect(left, 129f, width, 206f), new Color(.065f, .09f, .15f, .96f));
        PickTargetMode(new Rect(left + 8, 136, width - 16, 29), PracticeTargetMode.Dummies, "Bia thường");
        PickTargetMode(new Rect(left + 8, 168, width - 16, 29), PracticeTargetMode.BossDummy, "Bia boss · 1.500 HP");
        PickTargetMode(new Rect(left + 8, 200, width - 16, 29), PracticeTargetMode.AttackingBoss, "Boss tấn công · 2.500 HP");
        if (targetMode == PracticeTargetMode.Dummies)
        {
            bool moving = GUI.Toggle(new Rect(left + 8, 234, width - 16, 23), targetsMove, "Bia di chuyển");
            bool sturdy = GUI.Toggle(new Rect(left + 8, 260, width - 16, 23), sturdyTargets, "Tất cả bia 100 HP");
            if (moving != targetsMove || sturdy != sturdyTargets)
            {
                targetsMove = moving;
                sturdyTargets = sturdy;
                ResetPracticeTargets();
            }
        }
        if (GUI.Button(new Rect(left + 8, 296, width - 16, 29), "Đặt lại quái")) ResetPracticeTargets();
    }

    private void PickTargetMode(Rect rect, PracticeTargetMode mode, string caption)
    {
        if (!GUI.Button(rect, mode == targetMode ? "✓ " + caption : caption) || mode == targetMode) return;
        targetMode = mode;
        ResetPracticeTargets();
    }

    private void DrawCards()
    {
        float appear = Mathf.SmoothStep(0f, 1f, (Time.unscaledTime - openedAt) / .23f);
        Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(.01f, .02f, .06f, .86f));
        int columns = Mathf.Max(1, Screen.width < 700 ? Mathf.Min(2, cards.Count) : cards.Count);
        int rows = (cards.Count + columns - 1) / columns;
        float width = Mathf.Min(1120, Screen.width - 30f);
        float cardHeight = Mathf.Clamp((Screen.height - 130f) / rows - 12f, 125f, 244f);
        const float gap = 10f, margin = 16f, header = 78f;
        float height = header + margin + rows * cardHeight + (rows - 1) * gap;
        float left = (Screen.width - width) / 2f;
        float top = (Screen.height - height) / 2f + (1f - appear) * 22f;
        Fill(new Rect(left, top, width, height), new Color(.06f, .08f, .14f));
        GUI.Label(new Rect(left, top + 11f, width, 34f), $"LÊN CẤP {activeChoiceLevel}", title);
        string instruction = stage switch
        {
            Stage.Branch => chosenPath == null ? "Chọn hệ" : "Chọn chuyên nhánh",
            Stage.Passive => "Chọn kỹ năng bị động",
            Stage.BranchUpgrade => $"Chọn lõi nâng cấp {branchName}",
            Stage.FirstCore => "Chọn Lõi 1 · Q",
            Stage.SecondCore => "Chọn Lõi 2 · E",
            _ => "Chọn chiêu cuối · R"
        };
        GUI.Label(new Rect(left, top + 45f, width, 27f), instruction, label);
        float cardWidth = (width - 2f * margin - (columns - 1) * gap) / columns;
        for (int i = 0; i < cards.Count; i++)
        {
            Rect rect = new Rect(left + margin + (cardWidth + gap) * (i % columns),
                top + header + (cardHeight + gap) * (i / columns), cardWidth, cardHeight);
            Card card = cards[i];
            Fill(rect, new Color(.10f, .14f, .23f));
            Fill(new Rect(rect.x, rect.y, rect.width, 3), new Color(.20f, .67f, .80f));
            float iconSize = Mathf.Min(62f, cardHeight * .32f);
            float textTop = card.Icon >= 0 ? rect.y + iconSize + 9f : rect.y + 12f;
            if (card.Artwork != null)
            {
                if (stage == Stage.Branch) iconSize = Mathf.Min(104f, cardHeight * .43f, cardWidth - 20f);
                var icon = new Rect(rect.center.x - iconSize * .5f, rect.y + 11f, iconSize, iconSize);
                GUI.DrawTexture(icon, card.Artwork, ScaleMode.ScaleToFit);
                textTop = icon.yMax + 3f;
            }
            else if (icons != null && card.Icon >= 0)
            {
                var icon = new Rect(rect.center.x - iconSize * .5f, rect.y + 11f, iconSize, iconSize);
                var uv = new Rect((card.Icon % 4) / 4f, 1f - (card.Icon / 4 + 1) / 8f, .25f, .125f);
                GUI.DrawTextureWithTexCoords(icon, icons, uv);
            }
            float textHeight = rect.yMax - textTop - 49f;
            string content = string.IsNullOrEmpty(card.Detail) ? card.Name : card.Name + "\n" + card.Detail;
            GUI.Label(new Rect(rect.x + 8, textTop, rect.width - 16, textHeight), content, label);
            if (GUI.Button(new Rect(rect.x + 10, rect.yMax - 43, rect.width - 20, 32), "CHỌN", button))
            {
                Choose(card);
                return;
            }
        }
    }

    private static GUIStyle Style(GUIStyle skin, int size, FontStyle font)
    {
        var style = new GUIStyle(skin)
        { alignment = TextAnchor.MiddleCenter, fontSize = size, fontStyle = font, wordWrap = true };
        style.normal.textColor = Color.white;
        return style;
    }

    private static void Fill(Rect rect, Color color)
    {
        Color previous = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = previous;
    }
}
