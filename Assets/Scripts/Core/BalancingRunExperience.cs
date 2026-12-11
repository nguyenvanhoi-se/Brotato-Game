using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerHealth))]
public sealed class BalancingRunExperience : MonoBehaviour
{
    [SerializeField] private EnemySpawner enemySpawner;
    private MageExperience experience;
    private PlayerHealth playerHealth;
    private PlayerController playerMovement;
    private WeaponAim weaponAim;
    private int totalExperienceEarned;
    private int enemiesRewarded;
    private int statLevels;
    private int appliedHealthBonus;

    public int TotalExperienceEarned => totalExperienceEarned;
    public int EnemiesRewarded => enemiesRewarded;
    public MageExperience Experience => experience;
    public int StatLevels => statLevels;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
        playerMovement = GetComponent<PlayerController>();
        weaponAim = GetComponentInChildren<WeaponAim>(true);
        experience = GetComponent<MageExperience>();
        if (experience == null) experience = gameObject.AddComponent<MageExperience>();
        experience.ConfigureCurve(GameplayProgressionRules.LiveFirstLevelXp,
            GameplayProgressionRules.LiveXpIncreasePerLevel, GameplayProgressionRules.MaxLevel);
        experience.LevelReached += OnLevelReached;
    }

    private void Start()
    {
        if (GameplayProgressionRules.GivesStats(experience.Level))
        {
            statLevels++;
            ApplyStatGrowth();
        }
    }

    private void OnEnable() => EnemyHealth.Defeated += OnEnemyDefeated;

    private void OnDisable() => EnemyHealth.Defeated -= OnEnemyDefeated;

    private void OnDestroy()
    {
        if (experience != null) experience.LevelReached -= OnLevelReached;
    }

    private void OnEnemyDefeated(EnemyHealth enemy)
    {
        if (enemySpawner == null || !enemySpawner.OwnsEnemy(enemy) ||
            experience == null || experience.Level >= experience.LevelLimit) return;

        int reward = enemy.ExperienceReward >= 0
            ? enemy.ExperienceReward
            : Mathf.CeilToInt(enemy.MaxHealth * GameplayProgressionRules.XpPerEnemyHp);
        if (reward <= 0) return;

        totalExperienceEarned += reward;
        enemiesRewarded++;
        experience.AddExperience(reward);
        Debug.Log($"[Progression] +{reward} EXP · tổng {totalExperienceEarned} · cấp {experience.Level}/{experience.LevelLimit} " +
                  $"({experience.CurrentExperience}/{experience.ExperienceToNextLevel}).", this);
    }

    private void OnLevelReached(int level)
    {
        if (GameplayProgressionRules.GivesStats(level))
        {
            statLevels++;
            ApplyStatGrowth();
        }

        Debug.Log($"[Progression] đạt cấp {level} · mốc chỉ số {statLevels}.", this);
    }

    private void ApplyStatGrowth()
    {
        if (playerHealth != null)
        {
            int baseHealth = Mathf.Max(1, playerHealth.MaxHealth - appliedHealthBonus);
            int targetHealthBonus = Mathf.RoundToInt(baseHealth * GameplayProgressionRules.HealthPerStatLevel * statLevels);
            int gainedHealth = targetHealthBonus - appliedHealthBonus;
            if (gainedHealth > 0)
            {
                playerHealth.IncreaseMaximumHealthAndHeal(gainedHealth);
                appliedHealthBonus = targetHealthBonus;
            }
        }

        if (playerMovement != null)
            playerMovement.LevelUpSpeedMultiplier = 1f + GameplayProgressionRules.MovementPerStatLevel * statLevels;
        if (weaponAim != null)
            weaponAim.SetProgressionDamageMultiplier(1f + GameplayProgressionRules.DamagePerStatLevel * statLevels);
    }

    private void OnGUI()
    {
        if (experience == null) return;
        string progress = experience.Level >= experience.LevelLimit
            ? $"Level {experience.Level}/{experience.LevelLimit} · MAX"
            : $"Level {experience.Level}/{experience.LevelLimit} · EXP {experience.CurrentExperience}/{experience.ExperienceToNextLevel}";
        Rect panel = new Rect(235f, 15f, 225f, 66f);
        GUI.Box(panel, GUIContent.none);
        GUI.Label(new Rect(panel.x + 8f, panel.y + 4f, panel.width - 16f, 20f), progress);

        Rect bar = new Rect(panel.x + 8f, panel.y + 27f, panel.width - 16f, 10f);
        GUI.Box(bar, GUIContent.none);
        float fill = experience.Level >= experience.LevelLimit ? 1f
            : experience.ExperienceToNextLevel > 0
                ? Mathf.Clamp01((float)experience.CurrentExperience / experience.ExperienceToNextLevel)
                : 0f;
        if (fill > 0f)
            GUI.Box(new Rect(bar.x, bar.y, bar.width * fill, bar.height), GUIContent.none);

        GUI.Label(new Rect(panel.x + 8f, panel.y + 40f, panel.width - 16f, 20f),
            $"Tổng EXP nhận: {totalExperienceEarned}");
    }
}
