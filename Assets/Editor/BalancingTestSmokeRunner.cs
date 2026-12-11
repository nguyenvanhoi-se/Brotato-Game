#if UNITY_EDITOR
using UnityEditor;
using System.Reflection;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class BalancingTestSmokeRunner
{
    // Mirrors the explicit TASK-04 curve; runtime remains the source that applies it.
    private const int FirstLevelXp = 10;
    private const int XpIncreasePerLevel = 5;
    private const int LevelCap = 50;
    private const float DefaultXpPerEnemyHp = .25f;
    private const string TimedForestPendingKey = "Brotato.BalancingTest.TimedForestPending";
    private const string BossSupportPendingKey = "Brotato.BalancingTest.BossSupportPending";
    private const string TimedAllMapsPendingKey = "Brotato.BalancingTest.TimedAllMapsPending";
    private static bool verifyRestart;
    private static bool timedFarmActive;
    private static double timedFarmDeadline;
    private static float timedPhaseStartedAt;
    private static int timedLastPhase;
    private static readonly List<float> timedPhaseDurations = new List<float>(3);
    private static bool bossSupportSmokeActive;
    private static double bossSupportDeadline;
    private static double bossWindowEndedAt;
    private static int bossSupportSpawnBaseline;
    private static bool bossWindowObservedEnd;
    private static int bossAttemptsAtWindowEnd;
    private static int bossCapBlockedAtWindowEnd;
    private static PlayerHealth bossSmokePlayer;
    private static bool timedAllMapsActive;
    private static double timedAllMapsDeadline;
    private static int timedAllLastMap;
    private static int timedAllLastPhase;
    private static int timedAllBossSkipMap = -1;
    private static float timedAllPhaseStartedAt;
    private static readonly float[] timedAllDurations = new float[12];
    private static readonly bool[] timedAllRecorded = new bool[12];
    private static PlayerHealth timedAllPlayer;
    private static PlayerController timedAllMovement;
    private static bool timedAllMovementWasEnabled;
    private static WeaponAim[] timedAllWeapons;
    private static bool[] timedAllWeaponsWereEnabled;

    static BalancingTestSmokeRunner()
    {
        EditorApplication.playModeStateChanged += state =>
        {
            if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(TimedForestPendingKey, false))
            {
                SessionState.SetBool(TimedForestPendingKey, false);
                EditorApplication.delayCall += RunTimedForestSmoke;
            }
            else if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(BossSupportPendingKey, false))
            {
                SessionState.SetBool(BossSupportPendingKey, false);
                EditorApplication.delayCall += StartBossSupportSmoke;
            }
            else if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(TimedAllMapsPendingKey, false))
            {
                SessionState.SetBool(TimedAllMapsPendingKey, false);
                EditorApplication.delayCall += StartTimedAllMapsSmoke;
            }
            else if (state == PlayModeStateChange.ExitingPlayMode)
            {
                SessionState.SetBool(TimedForestPendingKey, false);
                SessionState.SetBool(BossSupportPendingKey, false);
                SessionState.SetBool(TimedAllMapsPendingKey, false);
                timedFarmActive = false;
                EditorApplication.update -= TickTimedForestSmoke;
                bossSupportSmokeActive = false;
                EditorApplication.update -= TickBossSupportSmoke;
                timedAllMapsActive = false;
                EditorApplication.update -= TickTimedAllMapsSmoke;
            }
        };
    }

    [MenuItem("Tools/Brotato/Run Balancing Test XP Smoke (Play Mode)")]
    private static void RunXpSmoke()
    {
        if (!EditorApplication.isPlaying || SceneManager.GetActiveScene().name != "BalancingTest")
        {
            Debug.LogError("Run XP Smoke cần BalancingTest đang ở Play Mode.");
            return;
        }

        BalancingRunExperience run = Object.FindFirstObjectByType<BalancingRunExperience>();
        EnemySpawner spawner = Object.FindFirstObjectByType<EnemySpawner>();
        if (run == null || spawner == null)
        {
            Debug.LogError("BalancingTest thiếu BalancingRunExperience hoặc EnemySpawner.");
            return;
        }

        int before = run.TotalExperienceEarned;
        EnemyHealth target = spawner.FirstLivingEnemy();
        if (target == null)
        {
            Debug.LogError("XP Smoke: chờ EnemySpawner sinh ít nhất một quái trước khi chạy.");
            return;
        }

        int expectedReward = target.ExperienceReward >= 0
            ? target.ExperienceReward
            : Mathf.CeilToInt(target.MaxHealth * DefaultXpPerEnemyHp);
        target.TakeDamage(int.MaxValue);
        int afterFirstHit = run.TotalExperienceEarned;
        target.TakeDamage(int.MaxValue);
        bool singleAward = afterFirstHit == before + expectedReward && run.TotalExperienceEarned == afterFirstHit;

        GameObject progressionObject = new GameObject("Transient XP Curve Check");
        MageExperience curve = progressionObject.AddComponent<MageExperience>();
        curve.ConfigureCurve(FirstLevelXp, XpIncreasePerLevel, LevelCap);
        curve.AddExperience(72);
        int overflowLevel = curve.Level;
        int overflowExperience = curve.CurrentExperience;
        int overflowThreshold = curve.ExperienceToNextLevel;
        bool overflow = overflowLevel == 5 && overflowExperience == 2 && overflowThreshold == 30;

        (int level, int totalXp)[] checkpoints = { (4, 45), (15, 595), (28, 2025), (40, 4095), (50, 6370) };
        bool milestones = true;
        foreach ((int level, int totalXp) checkpoint in checkpoints)
        {
            GameObject milestoneObject = new GameObject($"Transient Level {checkpoint.level} Check");
            MageExperience milestone = milestoneObject.AddComponent<MageExperience>();
            milestone.ConfigureCurve(FirstLevelXp, XpIncreasePerLevel, LevelCap);
            milestone.AddExperience(checkpoint.totalXp);
            milestones &= milestone.Level == checkpoint.level && milestone.CurrentExperience == 0;
            Object.Destroy(milestoneObject);
        }

        GameObject capObject = new GameObject("Transient XP Cap Check");
        MageExperience cap = capObject.AddComponent<MageExperience>();
        cap.ConfigureCurve(FirstLevelXp, XpIncreasePerLevel, LevelCap);
        cap.AddExperience(6370);
        bool capReached = cap.Level == 50 && cap.CurrentExperience == 0;

        Object.Destroy(progressionObject);
        Object.Destroy(capObject);
        if (singleAward && overflow && milestones && capReached)
            Debug.Log($"[XP Smoke] PASS: kill reward exactly once (+{expectedReward}); multi-level overflow L{overflowLevel} " +
                      $"{overflowExperience}/{overflowThreshold}; L4/15/28/40/50 thresholds PASS; 6,370 EXP => L{cap.Level}.");
        else
            Debug.LogError($"[XP Smoke] FAIL: singleAward={singleAward}, overflow={overflow}, milestones={milestones}, cap={capReached}.");
    }

    [MenuItem("Tools/Brotato/Run Balancing Test Stat Growth Smoke (Play Mode)")]
    private static void RunStatGrowthSmoke()
    {
        if (!EditorApplication.isPlaying || SceneManager.GetActiveScene().name != "BalancingTest")
        {
            Debug.LogError("Stat Growth Smoke cần BalancingTest đang ở Play Mode.");
            return;
        }

        BalancingRunExperience progression = Object.FindFirstObjectByType<BalancingRunExperience>();
        PlayerHealth health = Object.FindFirstObjectByType<PlayerHealth>();
        PlayerController movement = Object.FindFirstObjectByType<PlayerController>();
        WeaponAim weapon = Object.FindFirstObjectByType<WeaponAim>();
        if (progression == null || health == null || movement == null || weapon == null)
        {
            Debug.LogError("Stat Growth Smoke: thiếu progression, PlayerHealth, PlayerController hoặc WeaponAim.");
            return;
        }

        MageExperience xp = progression.Experience;
        while (xp.Level < 4)
            xp.AddExperience(xp.ExperienceToNextLevel - xp.CurrentExperience);

        bool passed = xp.Level == 4 && progression.StatLevels == 3 && health.MaxHealth == 130 &&
                      Mathf.Abs(movement.LevelUpSpeedMultiplier - 1.075f) < .001f &&
                      Mathf.Abs(weapon.ProgressionDamageMultiplier - 1.3f) < .001f;
        string message = $"[Stat Growth Smoke] {(passed ? "PASS" : "FAIL")}: level={xp.Level}, " +
                         $"statMilestones={progression.StatLevels}, HP={health.CurrentHealth}/{health.MaxHealth}, " +
                         $"speedMultiplier={movement.LevelUpSpeedMultiplier:0.000}, " +
                         $"damageMultiplier={weapon.ProgressionDamageMultiplier:0.000}.";

        GameObject enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Prefabs/Enemy/Normal/Brown/Enemy_Normal_Brown.prefab");
        Transform firePoint = (Transform)typeof(WeaponAim)
            .GetField("firePoint", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(weapon);
        Collider2D targetCollider = null;
        EnemyHealth targetHealth = null;
        Bullet testBullet = null;
        GameObject targetObject = null;
        bool wasEnabled = weapon.enabled;
        Quaternion originalRotation = weapon.transform.rotation;
        var existingBullets = new HashSet<Bullet>(Object.FindObjectsByType<Bullet>(FindObjectsSortMode.None));
        if (enemyPrefab != null && firePoint != null)
        {
            targetObject = Object.Instantiate(enemyPrefab, firePoint.position + Vector3.right * .75f,
                Quaternion.identity);
            EnemyController controller = targetObject.GetComponent<EnemyController>();
            if (controller != null) controller.enabled = false;
            EnemyGrowth growth = targetObject.GetComponent<EnemyGrowth>();
            if (growth != null) growth.enabled = false;
            targetHealth = targetObject.GetComponent<EnemyHealth>();
            targetHealth.InitializeHealth(100, 0);
            targetCollider = targetObject.GetComponent<Collider2D>();

            weapon.enabled = false;
            weapon.transform.rotation = Quaternion.identity;
            typeof(WeaponAim).GetField("nextFireTime", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(weapon, 0f);
            typeof(WeaponAim).GetMethod("Shoot", BindingFlags.Instance | BindingFlags.NonPublic)?.Invoke(weapon, null);
            foreach (Bullet candidate in Object.FindObjectsByType<Bullet>(FindObjectsSortMode.None))
                if (!existingBullets.Contains(candidate)) { testBullet = candidate; break; }
            if (testBullet != null && targetCollider != null)
                typeof(Bullet).GetMethod("OnTriggerEnter2D", BindingFlags.Instance | BindingFlags.NonPublic)
                    ?.Invoke(testBullet, new object[] { targetCollider });
        }

        bool leveledShotPassed = targetHealth != null && targetHealth.CurrentHealth == 87;
        passed &= leveledShotPassed;
        message += $" leveledShot={((leveledShotPassed) ? 13 : targetHealth != null ? 100 - targetHealth.CurrentHealth : 0)}/13 " +
                   $"(bulletCreated={testBullet != null}, targetFound={targetHealth != null}, colliderFound={targetCollider != null}).";
        if (testBullet != null) { testBullet.gameObject.SetActive(false); Object.Destroy(testBullet.gameObject); }
        if (targetObject != null) { targetObject.SetActive(false); Object.Destroy(targetObject); }
        weapon.transform.rotation = originalRotation;
        weapon.enabled = wasEnabled;

        if (passed) Debug.Log(message);
        else Debug.LogError(message);
    }

    [MenuItem("Tools/Brotato/Run Melee Live Enemy Compatibility Smoke")]
    private static void RunMeleeLiveEnemyCompatibilitySmoke()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("Melee live-enemy compatibility smoke must run in Edit Mode.");
            return;
        }

        GameObject enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Prefabs/Enemy/Normal/Brown/Enemy_Normal_Brown.prefab");
        MethodInfo bindTargets = typeof(MeleeController).GetMethod("SetIntegratedTargets",
            BindingFlags.Instance | BindingFlags.NonPublic);
        if (enemyPrefab == null || bindTargets == null)
        {
            Debug.LogError("Melee live-enemy compatibility smoke: missing Brown prefab or integrated target API.");
            return;
        }

        GameObject controllerObject = new GameObject("Transient Melee Live Target Smoke");
        controllerObject.SetActive(false);
        MeleeController controller = controllerObject.AddComponent<MeleeController>();
        GameObject prefabTarget = Object.Instantiate(enemyPrefab);
        prefabTarget.SetActive(false);
        EnemyHealth prefabHealth = prefabTarget.GetComponent<EnemyHealth>();

        GameObject noBodyTarget = new GameObject("Transient Enemy Without Rigidbody");
        noBodyTarget.SetActive(false);
        noBodyTarget.AddComponent<SpriteRenderer>();
        EnemyHealth noBodyHealth = noBodyTarget.AddComponent<EnemyHealth>();

        bool passed = false;
        string details;
        try
        {
            bindTargets.Invoke(controller, new object[] { new[] { prefabHealth } });
            object[] meleeTargets = (object[])typeof(MeleeController)
                .GetField("trainingTargets", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.GetValue(controller);
            object first = meleeTargets != null && meleeTargets.Length > 0 ? meleeTargets[0] : null;
            EnemyHealth acceptedPrefabTarget = first != null
                ? (EnemyHealth)first.GetType().GetField("LiveEnemy").GetValue(first) : null;
            bool ordinaryTargetAccepted = acceptedPrefabTarget == prefabHealth;

            bindTargets.Invoke(controller, new object[] { new[] { noBodyHealth } });
            meleeTargets = (object[])typeof(MeleeController)
                .GetField("trainingTargets", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.GetValue(controller);
            first = meleeTargets != null && meleeTargets.Length > 0 ? meleeTargets[0] : null;
            EnemyHealth acceptedNoBodyTarget = first != null
                ? (EnemyHealth)first.GetType().GetField("LiveEnemy").GetValue(first) : null;
            Vector3 noBodyStart = noBodyTarget.transform.position;
            MethodInfo shift = first?.GetType().GetMethod("Shift", BindingFlags.Instance | BindingFlags.Public);
            shift?.Invoke(first, new object[] { Vector3.right });
            bool noBodyTargetShifted = Vector3.Distance(noBodyTarget.transform.position, noBodyStart + Vector3.right) < .001f;
            passed = ordinaryTargetAccepted && acceptedNoBodyTarget == noBodyHealth && noBodyTargetShifted;
            details = $"ordinaryPrefabAccepted={ordinaryTargetAccepted}, noRigidbodyAccepted={acceptedNoBodyTarget == noBodyHealth}, noRigidbodyShifted={noBodyTargetShifted}.";
        }
        catch (TargetInvocationException exception)
        {
            details = $"target binding threw {exception.InnerException?.GetType().Name}: {exception.InnerException?.Message}";
        }
        finally
        {
            Object.DestroyImmediate(controllerObject);
            Object.DestroyImmediate(prefabTarget);
            Object.DestroyImmediate(noBodyTarget);
        }

        if (passed) Debug.Log($"[Melee Live Enemy Compatibility] PASS: {details}");
        else Debug.LogError($"[Melee Live Enemy Compatibility] FAIL: {details}");
    }

    [MenuItem("Tools/Brotato/Run Live Player Rebind Smoke")]
    private static void RunLivePlayerRebindSmoke()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("Live player rebind smoke must run in Edit Mode.");
            return;
        }

        Time.timeScale = 1f;
        GameObject root = new GameObject("Transient Live Player Rebind Smoke");
        GameObject enemies = new GameObject("Transient Spawned Enemy Roster");
        GameObject playerA = new GameObject("Transient Player A");
        GameObject playerB = new GameObject("Transient Player B");
        GameObject enemyObject = new GameObject("Transient Chaser");
        GameObject rangedObject = new GameObject("Transient Ranged Chaser");
        GameObject cameraObject = new GameObject("Transient Spawn Camera");
        try
        {
            PlayerHealth healthA = playerA.AddComponent<PlayerHealth>();
            PlayerHealth healthB = playerB.AddComponent<PlayerHealth>();
            GameManager game = root.AddComponent<GameManager>();
            game.BindPlayerHealth(healthB);
            healthA.TakeDamage(100);
            bool oldPlayerIgnored = game.IsPlaying && healthA.CurrentHealth == 0;
            healthB.TakeDamage(100);
            bool newPlayerObserved = game.State == GameManager.GameState.GameOver;

            enemies.transform.position = Vector3.zero;
            enemyObject.transform.SetParent(enemies.transform);
            Rigidbody2D meleeBody = enemyObject.AddComponent<Rigidbody2D>();
            meleeBody.gravityScale = 0f;
            EnemyController melee = enemyObject.AddComponent<EnemyController>();
            rangedObject.transform.SetParent(enemies.transform);
            Rigidbody2D rangedBody = rangedObject.AddComponent<Rigidbody2D>();
            rangedBody.gravityScale = 0f;
            EnemyRangedMovement ranged = rangedObject.AddComponent<EnemyRangedMovement>();
            Camera spawnCamera = cameraObject.AddComponent<Camera>();
            EnemySpawner spawner = root.AddComponent<EnemySpawner>();
            typeof(EnemySpawner).GetField("enemiesParent", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(spawner, enemies.transform);
            EnemyHealth enemyHealth = enemyObject.AddComponent<EnemyHealth>();
            enemyHealth.InitializeHealth(42, 7);
            spawner.BindPlayerActor(playerB.transform, spawnCamera);

            Transform meleeTarget = (Transform)typeof(EnemyController)
                .GetField("target", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(melee);
            Transform rangedTarget = (Transform)typeof(EnemyRangedMovement)
                .GetField("target", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(ranged);
            bool chasersRebound = meleeTarget == playerB.transform && rangedTarget == playerB.transform;
            bool enemyStatsPreserved = enemyHealth.MaxHealth == 42 && enemyHealth.ExperienceReward == 7;
            bool passed = oldPlayerIgnored && newPlayerObserved && chasersRebound && enemyStatsPreserved;
            string details = $"oldHealthIgnored={oldPlayerIgnored}, newHealthObserved={newPlayerObserved}, " +
                $"meleeAndRangedRetargeted={chasersRebound}, enemyStatsPreserved={enemyStatsPreserved}.";
            if (passed) Debug.Log("[Live Player Rebind] PASS: " + details);
            else Debug.LogError("[Live Player Rebind] FAIL: " + details);
        }
        catch (System.Exception exception)
        {
            Debug.LogError($"[Live Player Rebind] FAIL: {exception.GetType().Name}: {exception.Message}");
        }
        finally
        {
            Time.timeScale = 1f;
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(enemies);
            Object.DestroyImmediate(playerA);
            Object.DestroyImmediate(playerB);
            Object.DestroyImmediate(enemyObject);
            Object.DestroyImmediate(rangedObject);
            Object.DestroyImmediate(cameraObject);
        }
    }

    [MenuItem("Tools/Brotato/Run Balancing Test Map Flow Smoke (Play Mode)")]
    private static void RunMapFlowSmoke()
    {
        if (!EditorApplication.isPlaying || SceneManager.GetActiveScene().name != "BalancingTest")
        {
            Debug.LogError("Run Map Flow Smoke cần BalancingTest đang ở Play Mode.");
            return;
        }

        WaveManager wave = Object.FindFirstObjectByType<WaveManager>();
        MapManager maps = Object.FindFirstObjectByType<MapManager>();
        GameManager game = Object.FindFirstObjectByType<GameManager>();
        BalancingRunExperience progression = Object.FindFirstObjectByType<BalancingRunExperience>();
        MethodInfo advance = typeof(WaveManager).GetMethod("AdvanceMapPhase", BindingFlags.Instance | BindingFlags.NonPublic);
        if (wave == null || maps == null || game == null || progression == null || advance == null)
        {
            Debug.LogError("Map Flow Smoke: scene thiếu một trong các thành phần vòng chơi.");
            return;
        }
        if (!game.IsPlaying || maps.CurrentMap != 0 || wave.CurrentPhase != 0)
        {
            Debug.LogError("Map Flow Smoke cần lượt mới ở Forest, pha 1 và trạng thái Playing.");
            return;
        }

        int levelBefore = progression.Experience.Level;
        int xpBefore = progression.Experience.CurrentExperience;
        for (int i = 0; i < 3; i++) advance.Invoke(wave, null);
        bool movedPastForest = maps.CurrentMap == 1 && wave.CurrentPhase == 0 && !wave.IsBossPhase;
        bool progressionPersisted = progression.Experience.Level == levelBefore &&
                                    progression.Experience.CurrentExperience == xpBefore;

        for (int i = 0; i < 3; i++) advance.Invoke(wave, null);
        bool bossWaitsForKill = maps.CurrentMap == 1 && wave.IsBossPhase &&
                                Mathf.Approximately(wave.RemainingTime, 45f) &&
                                game.State == GameManager.GameState.Playing;

        if (movedPastForest && progressionPersisted && bossWaitsForKill)
            Debug.Log("[Map Flow Smoke] PASS: Forest không có Boss; sang Moon giữ Level/EXP; Moon Boss chờ combat prefab, không tự thắng.");
        else
            Debug.LogError($"[Map Flow Smoke] FAIL: forest={movedPastForest}, progression={progressionPersisted}, bossWait={bossWaitsForKill}.");
    }

    [MenuItem("Tools/Brotato/Run Balancing Test Restart Smoke (Play Mode)")]
    private static void RunRestartSmoke()
    {
        if (!EditorApplication.isPlaying || SceneManager.GetActiveScene().name != "BalancingTest")
        {
            Debug.LogError("Run Restart Smoke cần BalancingTest đang ở Play Mode.");
            return;
        }

        GameManager game = Object.FindFirstObjectByType<GameManager>();
        BalancingRunExperience progression = Object.FindFirstObjectByType<BalancingRunExperience>();
        if (game == null || progression == null || progression.Experience == null)
        {
            Debug.LogError("Restart Smoke: thiếu GameManager hoặc progression.");
            return;
        }

        progression.Experience.AddExperience(30);
        PlayerHealth healthBefore = Object.FindFirstObjectByType<PlayerHealth>();
        PlayerController movementBefore = Object.FindFirstObjectByType<PlayerController>();
        WeaponAim weaponBefore = Object.FindFirstObjectByType<WeaponAim>();
        if (progression.Experience.Level <= 1 || healthBefore == null || movementBefore == null || weaponBefore == null)
        {
            Debug.LogError("Restart Smoke: không thể tạo trạng thái progression hoặc thiếu chỉ số Player trước restart.");
            return;
        }

        bool progressionApplied = progression.StatLevels > 1 && healthBefore.MaxHealth > 100 &&
                                  movementBefore.LevelUpSpeedMultiplier > 1f &&
                                  weaponBefore.ProgressionDamageMultiplier > 1f;
        if (!progressionApplied)
        {
            Debug.LogError("Restart Smoke: trạng thái trước restart chưa tăng các chỉ số Player.");
            return;
        }

        verifyRestart = true;
        SceneManager.sceneLoaded += VerifyRestartedScene;
        typeof(GameManager).GetMethod("RestartRound", BindingFlags.Instance | BindingFlags.NonPublic)
            ?.Invoke(game, null);
    }

    [MenuItem("Tools/Brotato/Run Balancing Test Map Data Smoke (Play Mode)")]
    private static void RunMapDataSmoke()
    {
        if (!EditorApplication.isPlaying || SceneManager.GetActiveScene().name != "BalancingTest")
        {
            Debug.LogError("Run Map Data Smoke cần BalancingTest đang ở Play Mode.");
            return;
        }

        MapManager maps = Object.FindFirstObjectByType<MapManager>();
        if (maps == null || maps.TotalMaps != 4)
        {
            Debug.LogError("Map Data Smoke: cần đủ bốn map.");
            return;
        }

        float[][] expectedIntervals =
        {
            new[] { 2.6f, 1.8f, 1.5f }, new[] { 1.8f, 1.3f, 1.1f },
            new[] { 1.55f, 1.2f, .95f }, new[] { 1.4f, 1.1f, .8f }
        };
        int[][] expectedCaps = { new[] { 5, 7, 8 }, new[] { 7, 10, 12 }, new[] { 9, 13, 16 }, new[] { 11, 16, 20 } };
        int[] expectedHp = { 15, 25, 35, 45 };
        int[] expectedXp = { 13, 23, 29, 29 };
        bool valid = true;
        bool bossCombatAvailable = true;
        for (int m = 0; m < 4; m++)
        {
            MapSettings map = maps.SettingsAt(m);
            valid &= map != null && map.phases != null && map.phases.Length == 3 && map.eliteBudget == 4 + m;
            if (map == null || map.phases == null || map.phases.Length != 3) continue;
            for (int p = 0; p < 3; p++)
            {
                MapSpawnPhase phase = map.phases[p];
                valid &= Mathf.Approximately(phase.duration, 40f) &&
                         Mathf.Approximately(phase.spawnInterval, expectedIntervals[m][p]) &&
                         phase.maxEnemiesAlive == expectedCaps[m][p] && phase.spawnBatch == 1 &&
                         phase.enemyHealth == expectedHp[m] && phase.enemyDamage == 10 &&
                         phase.experienceReward == expectedXp[m] && phase.enemyPrefab != null;
            }

            if (m == 0) valid &= map.bossPhase == null || map.bossPhase.bossPrefab == null;
            else
            {
                valid &= map.bossPhase != null && map.bossPhase.bossPrefab != null &&
                         Mathf.Approximately(map.bossPhase.targetDuration, 45f) &&
                         map.bossPhase.supportPrefab != null && map.bossPhase.supportMaxAlive == 2 + m &&
                         Mathf.Approximately(map.bossPhase.supportSpawnInterval, m == 1 ? 6f : 7.5f);
                bossCombatAvailable &= map.bossPhase != null && map.bossPhase.bossPrefab != null &&
                                       map.bossPhase.bossPrefab.GetComponent<EnemyHealth>() != null;
            }
        }

        if (valid)
            Debug.Log($"[Map Data Smoke] PASS: 4 maps × 3×40s phases, serialized stats/caps/intervals/XP/budgets and Boss support settings valid. Boss combat prefabs present={bossCombatAvailable}.");
        else
            Debug.LogError("[Map Data Smoke] FAIL: serialized map phase configuration differs from the requested design.");
    }

    private static void VerifyRestartedScene(Scene scene, LoadSceneMode mode)
    {
        if (!verifyRestart || scene.name != "BalancingTest") return;
        verifyRestart = false;
        SceneManager.sceneLoaded -= VerifyRestartedScene;
        EditorApplication.delayCall += () =>
        {
            WaveManager wave = Object.FindFirstObjectByType<WaveManager>();
            MapManager maps = Object.FindFirstObjectByType<MapManager>();
            BalancingRunExperience run = Object.FindFirstObjectByType<BalancingRunExperience>();
            PlayerHealth health = Object.FindFirstObjectByType<PlayerHealth>();
            PlayerController movement = Object.FindFirstObjectByType<PlayerController>();
            WeaponAim weapon = Object.FindFirstObjectByType<WeaponAim>();
            bool reset = wave != null && maps != null && run != null && run.Experience != null &&
                         health != null && maps.CurrentMap == 0 && wave.CurrentPhase == 0 &&
                         run.Experience.Level == 1 && run.Experience.CurrentExperience == 0 &&
                         run.TotalExperienceEarned == 0 && health.CurrentHealth == health.MaxHealth &&
                         health.MaxHealth == 110 && run.StatLevels == 1 && movement != null &&
                         Mathf.Approximately(movement.LevelUpSpeedMultiplier, 1.025f) && weapon != null &&
                         Mathf.Approximately(weapon.ProgressionDamageMultiplier, 1.1f);
            if (reset) Debug.Log("[Restart Smoke] PASS: map, phase, level, EXP, HP, speed and damage growth reset after BalancingTest reload.");
            else Debug.LogError($"[Restart Smoke] FAIL: map={maps?.CurrentMap}, phase={wave?.CurrentPhase}, level={run?.Experience?.Level}, " +
                                $"xp={run?.Experience?.CurrentExperience}, totalXP={run?.TotalExperienceEarned}, " +
                                $"HP={health?.CurrentHealth}/{health?.MaxHealth}, statLevels={run?.StatLevels}, " +
                                $"speed={movement?.LevelUpSpeedMultiplier:0.###}, damage={weapon?.ProgressionDamageMultiplier:0.###}.");
        };
    }

    [MenuItem("Tools/Brotato/Run Balancing Test Timed Forest Smoke (Play Mode)")]
    private static void RunTimedForestSmoke()
    {
        if (!EditorApplication.isPlaying)
        {
            if (SceneManager.GetActiveScene().name != "BalancingTest")
            {
                Debug.LogError("Timed Forest Smoke cần mở BalancingTest.");
                return;
            }

            SessionState.SetBool(TimedForestPendingKey, true);
            EditorApplication.isPlaying = true;
            return;
        }

        if (SceneManager.GetActiveScene().name != "BalancingTest")
        {
            Debug.LogError("Timed Forest Smoke cần BalancingTest đang ở Play Mode.");
            return;
        }

        WaveManager wave = Object.FindFirstObjectByType<WaveManager>();
        MapManager maps = Object.FindFirstObjectByType<MapManager>();
        PlayerHealth player = Object.FindFirstObjectByType<PlayerHealth>();
        if (wave == null || maps == null || player == null || maps.CurrentMap != 0 || wave.CurrentPhase != 0)
        {
            Debug.LogError("Timed Forest Smoke cần lượt mới ở Forest, pha farm 1.");
            return;
        }

        Time.timeScale = 1f;
        player.SetDamageEnabled(false);
        timedFarmActive = true;
        timedFarmDeadline = EditorApplication.timeSinceStartup + 150d;
        timedPhaseStartedAt = Time.time;
        timedLastPhase = 0;
        timedPhaseDurations.Clear();
        EditorApplication.update += TickTimedForestSmoke;
        Debug.Log("[Timed Farm Smoke] Started: quan sát timer Play Mode thật trong ba pha Forest; Player tạm miễn sát thương để không kết thúc lượt sớm.");
    }

    [MenuItem("Tools/Brotato/Run Balancing Test Boss Support Smoke (Play Mode)")]
    private static void RunBossSupportSmoke()
    {
        if (!EditorApplication.isPlaying)
        {
            if (SceneManager.GetActiveScene().name != "BalancingTest")
            {
                Debug.LogError("Boss Support Smoke cần mở BalancingTest.");
                return;
            }
            SessionState.SetBool(BossSupportPendingKey, true);
            EditorApplication.isPlaying = true;
            return;
        }
        StartBossSupportSmoke();
    }

    private static void StartBossSupportSmoke()
    {
        if (!EditorApplication.isPlaying || SceneManager.GetActiveScene().name != "BalancingTest")
        {
            Debug.LogError("Boss Support Smoke cần BalancingTest đang ở Play Mode.");
            return;
        }

        MapManager maps = Object.FindFirstObjectByType<MapManager>();
        WaveManager wave = Object.FindFirstObjectByType<WaveManager>();
        EnemySpawner spawner = Object.FindFirstObjectByType<EnemySpawner>();
        if (maps == null || wave == null || spawner == null || maps.CurrentMap != 0 || wave.CurrentPhase != 0)
        {
            Debug.LogError("Boss Support Smoke cần lượt mới ở Forest, Farm 1.");
            return;
        }

        // Shorten only this runtime smoke window. The serialized design remains 45 seconds.
        maps.SettingsAt(1).bossPhase.targetDuration = 3f;
        maps.SettingsAt(1).bossPhase.supportSpawnInterval = .5f;
        bossSmokePlayer = Object.FindFirstObjectByType<PlayerHealth>();
        if (bossSmokePlayer == null)
        {
            Debug.LogError("Boss Support Smoke: thiếu PlayerHealth.");
            return;
        }
        bossSmokePlayer.SetDamageEnabled(false);
        MethodInfo advance = typeof(WaveManager).GetMethod("AdvanceMapPhase", BindingFlags.Instance | BindingFlags.NonPublic);
        if (advance == null)
        {
            Debug.LogError("Boss Support Smoke không tìm thấy transition handler.");
            return;
        }
        for (int i = 0; i < 6; i++) advance.Invoke(wave, null);

        GameManager game = Object.FindFirstObjectByType<GameManager>();
        if (maps.CurrentMap != 1 || !wave.IsBossPhase || game == null || !game.IsPlaying)
        {
            Debug.LogError("Boss Support Smoke: không vào được pha Boss Moon.");
            return;
        }

        bossSupportSpawnBaseline = spawner.SpawnSuccesses;
        bossSupportDeadline = EditorApplication.timeSinceStartup + 12d;
        bossWindowEndedAt = 0d;
        bossWindowObservedEnd = false;
        bossAttemptsAtWindowEnd = -1;
        bossCapBlockedAtWindowEnd = -1;
        bossSupportSmokeActive = true;
        EditorApplication.update += TickBossSupportSmoke;
        Debug.Log("[Boss Support Smoke] Started: Boss Moon 3s runtime-only target; thông số scene giữ 45s.");
    }

    private static void TickBossSupportSmoke()
    {
        if (!bossSupportSmokeActive) return;
        if (!EditorApplication.isPlaying)
        {
            FinishBossSupportSmoke("BLOCKED: Play Mode stopped before boss support smoke completed.", false);
            return;
        }

        MapManager maps = Object.FindFirstObjectByType<MapManager>();
        WaveManager wave = Object.FindFirstObjectByType<WaveManager>();
        EnemySpawner spawner = Object.FindFirstObjectByType<EnemySpawner>();
        GameManager game = Object.FindFirstObjectByType<GameManager>();
        if (maps == null || wave == null || spawner == null || game == null)
        {
            FinishBossSupportSmoke("FAIL: scene lost a required map/spawn/game component.", false);
            return;
        }

        if (!bossWindowObservedEnd && wave.RemainingTime <= 0f)
        {
            bossWindowObservedEnd = wave.IsBossPhase && maps.CurrentMap == 1 && game.IsPlaying;
            bossWindowEndedAt = EditorApplication.timeSinceStartup;
            bossAttemptsAtWindowEnd = spawner.SpawnAttempts;
            bossCapBlockedAtWindowEnd = spawner.CapBlocked;
        }
        if (bossWindowObservedEnd && EditorApplication.timeSinceStartup - bossWindowEndedAt >= 1d)
        {
            int supportSpawned = spawner.SpawnSuccesses - bossSupportSpawnBaseline;
            EnemyHealth[] alive = Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);
            EnemyHealth support = null;
            foreach (EnemyHealth enemy in alive)
                if (enemy != null && spawner.OwnsEnemy(enemy)) { support = enemy; break; }
            EnemyController supportController = support != null ? support.GetComponent<EnemyController>() : null;
            EnemyMeleeAttack supportAttack = support != null ? support.GetComponent<EnemyMeleeAttack>() : null;
            bool spawnStopped = spawner.SpawnAttempts == bossAttemptsAtWindowEnd &&
                                spawner.CapBlocked == bossCapBlockedAtWindowEnd;
            bool passed = supportSpawned > 0 && spawnStopped &&
                          spawner.AliveCount <= maps.SettingsAt(1).bossPhase.supportMaxAlive &&
                          wave.IsBossPhase && maps.CurrentMap == 1 && game.IsPlaying &&
                          support != null && support.MaxHealth >= 25 && support.ExperienceReward == 23 &&
                          support.GetComponent<EnemyGrowth>() != null && supportController != null &&
                          Mathf.Abs(supportController.MoveSpeed - 2.1f) < .01f &&
                          supportAttack != null && supportAttack.Damage == 10;
            FinishBossSupportSmoke($"{(passed ? "PASS" : "FAIL")}: supportSpawned={supportSpawned}, alive={spawner.AliveCount}/3, " +
                                   $"MoonBossTarget=0, map={maps.CurrentMap + 1}, state={game.State}, " +
                                   $"supportHP={(support != null ? support.MaxHealth : 0)} (spawn config 25; EnemyGrowth active), " +
                                   $"supportXP={(support != null ? support.ExperienceReward : -1)}, " +
                                   $"supportSpeed={(supportController != null ? supportController.MoveSpeed : -1f):0.0}, " +
                                   $"spawnStopped={spawnStopped}; Boss not cleared.", passed);
            return;
        }

        if (EditorApplication.timeSinceStartup > bossSupportDeadline)
            FinishBossSupportSmoke("FAIL: boss support smoke did not reach target-window end.", false);
    }

    private static void FinishBossSupportSmoke(string message, bool passed)
    {
        bossSupportSmokeActive = false;
        EditorApplication.update -= TickBossSupportSmoke;
        if (bossSmokePlayer != null) bossSmokePlayer.SetDamageEnabled(true);
        bossSmokePlayer = null;
        Time.timeScale = 1f;
        if (passed) Debug.Log("[Boss Support Smoke] " + message);
        else Debug.LogError("[Boss Support Smoke] " + message);
    }

    private static void TickTimedForestSmoke()
    {
        if (!timedFarmActive) return;
        if (!EditorApplication.isPlaying)
        {
            FinishTimedForestSmoke("BLOCKED: Play Mode stopped before Forest completed.", false);
            return;
        }

        WaveManager wave = Object.FindFirstObjectByType<WaveManager>();
        MapManager maps = Object.FindFirstObjectByType<MapManager>();
        if (wave == null || maps == null)
        {
            FinishTimedForestSmoke("FAIL: scene lost WaveManager or MapManager.", false);
            return;
        }

        if (maps.CurrentMap == 0 && wave.CurrentPhase > timedLastPhase)
        {
            timedPhaseDurations.Add(Time.time - timedPhaseStartedAt);
            timedPhaseStartedAt = Time.time;
            timedLastPhase = wave.CurrentPhase;
        }

        if (maps.CurrentMap == 1 && wave.CurrentPhase == 0)
        {
            timedPhaseDurations.Add(Time.time - timedPhaseStartedAt);
            bool durationsValid = timedPhaseDurations.Count == 3;
            foreach (float duration in timedPhaseDurations)
                durationsValid &= Mathf.Abs(duration - 40f) <= 1.5f;

            string phaseTimes = string.Join("/", timedPhaseDurations.ConvertAll(x => x.ToString("0.0")));
            FinishTimedForestSmoke($"{(durationsValid ? "PASS" : "FAIL")}: Forest phase elapsed={phaseTimes}s; " +
                                   "transitioned to Moon farm 1.", durationsValid);
            return;
        }

        if (EditorApplication.timeSinceStartup > timedFarmDeadline)
            FinishTimedForestSmoke("FAIL: timed out before Forest moved to Moon.", false);
    }

    private static void FinishTimedForestSmoke(string message, bool passed)
    {
        timedFarmActive = false;
        EditorApplication.update -= TickTimedForestSmoke;
        PlayerHealth player = Object.FindFirstObjectByType<PlayerHealth>();
        if (player != null) player.SetDamageEnabled(true);
        Time.timeScale = 1f;
        if (passed) Debug.Log("[Timed Farm Smoke] " + message);
        else Debug.LogError("[Timed Farm Smoke] " + message);
    }

    [MenuItem("Tools/Brotato/Run Balancing Test Timed All Maps Smoke (Play Mode)")]
    private static void RunTimedAllMapsSmoke()
    {
        if (!EditorApplication.isPlaying)
        {
            if (SceneManager.GetActiveScene().name != "BalancingTest")
            {
                Debug.LogError("Timed All Maps Smoke cần mở BalancingTest.");
                return;
            }
            SessionState.SetBool(TimedAllMapsPendingKey, true);
            EditorApplication.isPlaying = true;
            return;
        }
        StartTimedAllMapsSmoke();
    }

    private static void StartTimedAllMapsSmoke()
    {
        if (!EditorApplication.isPlaying || SceneManager.GetActiveScene().name != "BalancingTest")
        {
            Debug.LogError("Timed All Maps Smoke cần BalancingTest đang ở Play Mode.");
            return;
        }

        MapManager maps = Object.FindFirstObjectByType<MapManager>();
        WaveManager wave = Object.FindFirstObjectByType<WaveManager>();
        timedAllPlayer = Object.FindFirstObjectByType<PlayerHealth>();
        if (maps == null || wave == null || timedAllPlayer == null || maps.TotalMaps != 4 ||
            maps.CurrentMap != 0 || wave.CurrentPhase != 0 || !wave.UsesMapPhases)
        {
            Debug.LogError("Timed All Maps Smoke cần một lượt mới ở Forest Farm 1 và đủ bốn map phase.");
            timedAllPlayer = null;
            return;
        }

        Time.timeScale = 1f;
        timedAllPlayer.SetDamageEnabled(false);
        // MapManager.RestoreFullHealth() re-enables damage after each map transition;
        // a large temporary runtime-only health pool keeps this timer-only smoke isolated.
        timedAllPlayer.IncreaseMaximumHealthAndHeal(100000);
        timedAllMovement = timedAllPlayer.GetComponent<PlayerController>();
        timedAllMovementWasEnabled = timedAllMovement != null && timedAllMovement.enabled;
        if (timedAllMovement != null) timedAllMovement.enabled = false;
        timedAllWeapons = timedAllPlayer.GetComponentsInChildren<WeaponAim>(true);
        timedAllWeaponsWereEnabled = new bool[timedAllWeapons.Length];
        for (int i = 0; i < timedAllWeapons.Length; i++)
        {
            timedAllWeaponsWereEnabled[i] = timedAllWeapons[i] != null && timedAllWeapons[i].enabled;
            if (timedAllWeapons[i] != null) timedAllWeapons[i].enabled = false;
        }

        System.Array.Clear(timedAllDurations, 0, timedAllDurations.Length);
        System.Array.Clear(timedAllRecorded, 0, timedAllRecorded.Length);
        timedAllLastMap = 0;
        timedAllLastPhase = 0;
        timedAllBossSkipMap = -1;
        timedAllPhaseStartedAt = Time.time;
        timedAllMapsDeadline = EditorApplication.timeSinceStartup + 600d;
        timedAllMapsActive = true;
        EditorApplication.update += TickTimedAllMapsSmoke;
        Debug.Log("[Timed All Maps Smoke] Started: quan sát 12 timer farm thật (40s mỗi pha, tổng 8 phút); Player không di chuyển/bắn/chịu damage.");
    }

    private static void TickTimedAllMapsSmoke()
    {
        if (!timedAllMapsActive) return;
        if (!EditorApplication.isPlaying)
        {
            FinishTimedAllMapsSmoke("BLOCKED: Play Mode stopped before all farm phases completed.", false);
            return;
        }

        MapManager maps = Object.FindFirstObjectByType<MapManager>();
        WaveManager wave = Object.FindFirstObjectByType<WaveManager>();
        GameManager game = Object.FindFirstObjectByType<GameManager>();
        if (maps == null || wave == null || game == null)
        {
            FinishTimedAllMapsSmoke("FAIL: scene lost a required map/wave/game component.", false);
            return;
        }

        if (maps.CurrentMap != timedAllLastMap)
        {
            RecordTimedAllMapPhase(timedAllLastMap, timedAllLastPhase, Time.time - timedAllPhaseStartedAt);
            timedAllLastMap = maps.CurrentMap;
            timedAllLastPhase = wave.CurrentPhase;
            timedAllPhaseStartedAt = Time.time;
            timedAllBossSkipMap = -1;
        }
        else if (wave.IsBossPhase)
        {
            RecordTimedAllMapPhase(timedAllLastMap, timedAllLastPhase, Time.time - timedAllPhaseStartedAt);
            if (maps.CurrentMap < maps.TotalMaps - 1 && timedAllBossSkipMap != maps.CurrentMap)
            {
                timedAllBossSkipMap = maps.CurrentMap;
                MethodInfo advance = typeof(WaveManager).GetMethod("AdvanceMapPhase", BindingFlags.Instance | BindingFlags.NonPublic);
                if (advance == null)
                {
                    FinishTimedAllMapsSmoke("FAIL: cannot bypass blocked Boss phase in Editor smoke.", false);
                    return;
                }
                Debug.Log($"[Timed All Maps Smoke] Skip Boss {maps.CurrentSettings.biomeName} using Editor test hook; no Boss outcome inferred.");
                advance.Invoke(wave, null);
                return;
            }

            if (maps.CurrentMap == maps.TotalMaps - 1)
            {
                bool durationsValid = true;
                var summary = new List<string>(12);
                for (int map = 0; map < maps.TotalMaps; map++)
                {
                    MapSettings settings = maps.SettingsAt(map);
                    for (int phase = 0; phase < 3; phase++)
                    {
                        int index = map * 3 + phase;
                        durationsValid &= timedAllRecorded[index] && Mathf.Abs(timedAllDurations[index] - 40f) <= 1.5f;
                        summary.Add($"{settings.biomeName}-{phase + 1}:{timedAllDurations[index]:0.0}s");
                    }
                }
                bool terminalState = wave.IsBossPhase && game.IsPlaying && maps.CurrentMap == 3;
                FinishTimedAllMapsSmoke($"{(durationsValid && terminalState ? "PASS" : "FAIL")}: " +
                    string.Join(" / ", summary) + $"; TundraBossEntered={terminalState}, no Boss cleared.", durationsValid && terminalState);
                return;
            }
        }
        else if (wave.CurrentPhase > timedAllLastPhase)
        {
            RecordTimedAllMapPhase(timedAllLastMap, timedAllLastPhase, Time.time - timedAllPhaseStartedAt);
            timedAllLastPhase = wave.CurrentPhase;
            timedAllPhaseStartedAt = Time.time;
        }

        if (EditorApplication.timeSinceStartup > timedAllMapsDeadline)
            FinishTimedAllMapsSmoke("FAIL: exceeded 10-minute deadline before reaching Tundra Boss.", false);
    }

    private static void RecordTimedAllMapPhase(int map, int phase, float duration)
    {
        int index = map * 3 + phase;
        if (index < 0 || index >= timedAllRecorded.Length || timedAllRecorded[index]) return;
        timedAllDurations[index] = duration;
        timedAllRecorded[index] = true;
        string biome = Object.FindFirstObjectByType<MapManager>()?.SettingsAt(map)?.biomeName ?? $"Map {map + 1}";
        Debug.Log($"[Timed All Maps Smoke] Farm timer PASS sample: {biome} phase {phase + 1} elapsed={duration:0.0}s.");
    }

    private static void FinishTimedAllMapsSmoke(string message, bool passed)
    {
        timedAllMapsActive = false;
        EditorApplication.update -= TickTimedAllMapsSmoke;
        if (timedAllPlayer != null) timedAllPlayer.SetDamageEnabled(true);
        if (timedAllMovement != null) timedAllMovement.enabled = timedAllMovementWasEnabled;
        if (timedAllWeapons != null)
            for (int i = 0; i < timedAllWeapons.Length; i++)
                if (timedAllWeapons[i] != null) timedAllWeapons[i].enabled = timedAllWeaponsWereEnabled[i];
        timedAllPlayer = null;
        timedAllMovement = null;
        timedAllWeapons = null;
        timedAllWeaponsWereEnabled = null;
        Time.timeScale = 1f;
        if (passed) Debug.Log("[Timed All Maps Smoke] " + message);
        else Debug.LogError("[Timed All Maps Smoke] " + message);
    }
}
#endif
