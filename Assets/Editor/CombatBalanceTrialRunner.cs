using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// Editor-only measurement in the copied scene. Nothing is saved from Play Mode.
[InitializeOnLoad]
public static class CombatBalanceTrialRunner
{
    private const string PendingKey = "Brotato.CombatBalance.Pending";
    private const string ModeKey = "Brotato.CombatBalance.Mode";
    private const string LightOnlyKey = "Brotato.CombatBalance.LightOnly";
    private const string MeleeOnlyKey = "Brotato.CombatBalance.MeleeOnly";
    private const string RangedOnlyKey = "Brotato.CombatBalance.RangedOnly";
    private const string SkillsKey = "Brotato.CombatBalance.Skills";
    private const string UltimateOnlyKey = "Brotato.CombatBalance.UltimateOnly";
    private const string TurretOnlyKey = "Brotato.CombatBalance.TurretOnly";
    private const string OtherUltimatesKey = "Brotato.CombatBalance.OtherUltimates";
    private const string BranchFilterKey = "Brotato.CombatBalance.BranchFilter";
    private const string IntermediateKey = "Brotato.CombatBalance.Intermediate";
    private const string GroupSizesKey = "Brotato.CombatBalance.GroupSizes";
    private const string SurvivalOnlyKey = "Brotato.CombatBalance.SurvivalOnly";
    private const string RepeatMultiTargetKey = "Brotato.CombatBalance.RepeatMultiTarget";
    private const string MovingOnlyKey = "Brotato.CombatBalance.MovingOnly";
    private const string LevelFilterKey = "Brotato.CombatBalance.LevelFilter";
    private const string TargetHpFilterKey = "Brotato.CombatBalance.TargetHpFilter";
    private static readonly BindingFlags InstanceFields = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    private static readonly List<string> rows = new List<string>();
    private static IEnumerator routine;
    private static EnemyHealth watchedTarget;
    private static EventInfo damageEvent;
    private static Action<EnemyHealth, int, bool> damageHandler;
    private static int damage, hits, criticalHits;
    private static float firstHit, lastHit;
    private static double deadline;
    private static bool proposed;
    private static bool lightOnly;
    private static bool meleeOnly;
    private static bool rangedOnly;
    private static bool skillsOnly;
    private static bool ultimateOnly;
    private static bool turretOnly;
    private static bool otherUltimatesOnly;
    private static string branchFilter = string.Empty;
    private static bool intermediate;
    private static bool survivalOnly;
    private static bool repeatMultiTarget;
    private static bool movingOnly;
    private static string levelFilter = string.Empty;
    private static int targetHpFilter;
    private static int[] groupSizes = { 3 };
    private static int forcedUltimateChoice = -1;
    private static HashSet<EnemyHealth> watchedGroup;
    private static readonly HashSet<EnemyHealth> damagedGroup = new HashSet<EnemyHealth>();
    private static int areaDamage;
    private static int groupHitEvents;

    static CombatBalanceTrialRunner()
    {
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    [MenuItem("Tools/Brotato/Combat Balance/Measure Baseline")]
    private static void MeasureBaseline() => Begin(false, false, false, false, false);

    [MenuItem("Tools/Brotato/Combat Balance/Measure Baseline Light")]
    private static void MeasureBaselineLight() => Begin(false, true, false, false, false);

    [MenuItem("Tools/Brotato/Combat Balance/Measure Baseline Melee")]
    private static void MeasureBaselineMelee() => Begin(false, false, true, false, false);

    [MenuItem("Tools/Brotato/Combat Balance/Measure Baseline Gun Mage")]
    private static void MeasureBaselineRanged() => Begin(false, false, false, true, false);

    [MenuItem("Tools/Brotato/Combat Balance/Measure Baseline Skills")]
    private static void MeasureBaselineSkills() => Begin(false, false, false, false, true);

    [MenuItem("Tools/Brotato/Combat Balance/Measure Proposed")]
    private static void MeasureProposed() => Begin(true, false, false, false, false);

    [MenuItem("Tools/Brotato/Combat Balance/Measure Proposed Melee")]
    private static void MeasureProposedMelee() => Begin(true, false, true, false, false);

    [MenuItem("Tools/Brotato/Combat Balance/Measure Proposed Gun Mage")]
    private static void MeasureProposedRanged() => Begin(true, false, false, true, false);

    [MenuItem("Tools/Brotato/Combat Balance/Measure Proposed Skills")]
    private static void MeasureProposedSkills() => Begin(true, false, false, false, true);

    [MenuItem("Tools/Brotato/Combat Balance/Measure Baseline Melee Skills")]
    private static void MeasureBaselineMeleeSkills() => Begin(false, false, true, false, true);

    [MenuItem("Tools/Brotato/Combat Balance/Measure Proposed Melee Skills")]
    private static void MeasureProposedMeleeSkills() => Begin(true, false, true, false, true);

    [MenuItem("Tools/Brotato/Combat Balance/Measure Proposed Gun Mage Skills")]
    private static void MeasureProposedRangedSkills() => Begin(true, false, false, true, true);

    [MenuItem("Tools/Brotato/Combat Balance/Measure Baseline Gun R Cooldown")]
    private static void MeasureBaselineGunRCooldown() => Begin(false, false, false, false, true, true);

    [MenuItem("Tools/Brotato/Combat Balance/Measure Proposed Gun R Cooldown")]
    private static void MeasureProposedGunRCooldown() => Begin(true, false, false, false, true, true);

    [MenuItem("Tools/Brotato/Combat Balance/Measure Baseline Gun Turret Cooldown")]
    private static void MeasureBaselineGunTurretCooldown() => Begin(false, false, false, false, true, true, true);

    [MenuItem("Tools/Brotato/Combat Balance/Measure Proposed Gun Turret Cooldown")]
    private static void MeasureProposedGunTurretCooldown() => Begin(true, false, false, false, true, true, true);

    [MenuItem("Tools/Brotato/Combat Balance/Measure Baseline Gun Other Ultimates")]
    private static void MeasureBaselineGunOtherUltimates() => Begin(false, false, false, false, true, true, false, true);

    [MenuItem("Tools/Brotato/Combat Balance/Measure Proposed Gun Other Ultimates")]
    private static void MeasureProposedGunOtherUltimates() => Begin(true, false, false, false, true, true, false, true);

    [MenuItem("Tools/Brotato/Combat Balance/Measure QiSwordsman Baseline")]
    private static void MeasureQiBaseline() => Begin(false, false, true, false, false,
        branch: "QiSwordsman", onlyMoving: true);

    [MenuItem("Tools/Brotato/Combat Balance/Measure QiSwordsman Proposed")]
    private static void MeasureQiProposed() => Begin(true, false, true, false, false,
        branch: "QiSwordsman", onlyMoving: true);

    [MenuItem("Tools/Brotato/Combat Balance/Measure Light Baseline")]
    private static void MeasureLightBaseline() => Begin(false, true, false, false, false,
        branch: "Light", onlyMoving: true, levels: "4,15", targetHp: 100);

    [MenuItem("Tools/Brotato/Combat Balance/Measure Light Proposed")]
    private static void MeasureLightProposed() => Begin(true, true, false, false, false,
        branch: "Light", onlyMoving: true, levels: "4,15", targetHp: 100);

    [MenuItem("Tools/Brotato/Combat Balance/Measure C Representative SMG")]
    private static void MeasureCRepresentativeSmg() => Begin(true, false, false, true, false,
        branch: "SMG", levels: "15,28,40,50", targetHp: 100, useIntermediate: true);

    [MenuItem("Tools/Brotato/Combat Balance/Measure C Representative QiSwordsman")]
    private static void MeasureCRepresentativeQi() => Begin(true, false, true, false, false,
        branch: "QiSwordsman", levels: "15,28,40,50", targetHp: 100, useIntermediate: true);

    [MenuItem("Tools/Brotato/Combat Balance/Measure C Representative Light")]
    private static void MeasureCRepresentativeLight() => Begin(true, false, false, true, false,
        branch: "Light", levels: "15,28,40,50", targetHp: 100, useIntermediate: true);

    [MenuItem("Tools/Brotato/Combat Balance/Measure C QER MultiTarget")]
    private static void MeasureCMultiTarget() => Begin(true, false, false, false, true,
        levels: "50", targetHp: 100, useIntermediate: true, multiTargetSizes: "5,8");

    [MenuItem("Tools/Brotato/Combat Balance/Measure C Survival Representatives")]
    private static void MeasureCSurvivalRepresentatives() => Begin(true, false, false, false, false,
        levels: "15,50", targetHp: 100, useIntermediate: true, multiTargetSizes: "3,5,8", survival: true);

    [MenuItem("Tools/Brotato/Combat Balance/Measure C MultiTarget Repeat Shotgun")]
    private static void MeasureCShotgunRepeat() => Begin(true, false, false, false, true,
        branch: "Shotgun", levels: "50", targetHp: 100, useIntermediate: true,
        multiTargetSizes: "5,8", repeatMultiTarget: true);

    [MenuItem("Tools/Brotato/Combat Balance/Measure C MultiTarget Repeat QiSwordsman")]
    private static void MeasureCQiSwordsmanRepeat() => Begin(true, false, true, false, true,
        branch: "QiSwordsman", levels: "50", targetHp: 100, useIntermediate: true,
        multiTargetSizes: "5,8", repeatMultiTarget: true);

    [MenuItem("Tools/Brotato/Combat Balance/Measure C MultiTarget Repeat Light")]
    private static void MeasureCLightRepeat() => Begin(true, false, false, false, true,
        branch: "Light", levels: "50", targetHp: 100, useIntermediate: true,
        multiTargetSizes: "5,8", repeatMultiTarget: true);

    private static void Begin(bool useProposed, bool onlyLight, bool onlyMelee, bool onlyRanged, bool onlySkills,
        bool onlyUltimate = false, bool onlyTurret = false, bool onlyOtherUltimates = false, string branch = "",
        bool onlyMoving = false, string levels = "", int targetHp = 0, bool useIntermediate = false,
        string multiTargetSizes = "3", bool survival = false, bool repeatMultiTarget = false)
    {
        if (EditorApplication.isPlaying || SceneManager.GetActiveScene().name != "CombatBalanceTest")
            throw new InvalidOperationException("Open CombatBalanceTest.unity in Edit Mode first.");
        SessionState.SetString(ModeKey, useIntermediate ? "C" : useProposed ? "proposed" : "baseline");
        SessionState.SetBool(LightOnlyKey, onlyLight);
        SessionState.SetBool(MeleeOnlyKey, onlyMelee);
        SessionState.SetBool(RangedOnlyKey, onlyRanged);
        SessionState.SetBool(SkillsKey, onlySkills);
        SessionState.SetBool(UltimateOnlyKey, onlyUltimate);
        SessionState.SetBool(TurretOnlyKey, onlyTurret);
        SessionState.SetBool(OtherUltimatesKey, onlyOtherUltimates);
        SessionState.SetString(BranchFilterKey, branch);
        SessionState.SetBool(IntermediateKey, useIntermediate);
        SessionState.SetString(GroupSizesKey, multiTargetSizes);
        SessionState.SetBool(SurvivalOnlyKey, survival);
        SessionState.SetBool(RepeatMultiTargetKey, repeatMultiTarget);
        SessionState.SetBool(MovingOnlyKey, onlyMoving);
        SessionState.SetString(LevelFilterKey, levels);
        SessionState.SetInt(TargetHpFilterKey, targetHp);
        SessionState.SetBool(PendingKey, true);
        EditorApplication.isPlaying = true;
    }

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(PendingKey, false)) return;
        SessionState.SetBool(PendingKey, false);
        string mode = SessionState.GetString(ModeKey, "baseline");
        intermediate = mode == "C" || SessionState.GetBool(IntermediateKey, false);
        proposed = mode != "baseline";
        survivalOnly = SessionState.GetBool(SurvivalOnlyKey, false);
        repeatMultiTarget = SessionState.GetBool(RepeatMultiTargetKey, false);
        lightOnly = SessionState.GetBool(LightOnlyKey, false);
        meleeOnly = SessionState.GetBool(MeleeOnlyKey, false);
        rangedOnly = SessionState.GetBool(RangedOnlyKey, false);
        skillsOnly = SessionState.GetBool(SkillsKey, false);
        ultimateOnly = SessionState.GetBool(UltimateOnlyKey, false);
        turretOnly = SessionState.GetBool(TurretOnlyKey, false);
        otherUltimatesOnly = SessionState.GetBool(OtherUltimatesKey, false);
        branchFilter = SessionState.GetString(BranchFilterKey, string.Empty);
        CombatBalanceTrialSettings.Proposed = proposed;
        CombatBalanceTrialSettings.Intermediate = intermediate;
        movingOnly = SessionState.GetBool(MovingOnlyKey, false);
        levelFilter = SessionState.GetString(LevelFilterKey, string.Empty);
        targetHpFilter = SessionState.GetInt(TargetHpFilterKey, 0);
        groupSizes = ParseGroupSizes(SessionState.GetString(GroupSizesKey, "3"));
        forcedUltimateChoice = -1;
        var initialGun = Object.FindFirstObjectByType<GunSkillTestArena>();
        if (initialGun != null) Set(initialGun, "autoFire", false);
        if (initialGun != null) initialGun.GetComponentInChildren<PlayerHealth>().SetDamageEnabled(false);
        rows.Clear();
        rows.Add(survivalOnly
            ? "mode,path,branch,level,group_size,duration_s,alive_s,player_hp_start,player_hp_end,hp_lost,damage_dealt,hit_events,damaged_targets,defeated_targets,notes"
            : skillsOnly
            ? "mode,path,branch,level,slot,skill,target_hp,moving,group_size,trial,cast,hits,critical_hits,damage,area_damage,area_victims,group_kills,elapsed_s,cooldown_s,hp_before,hp_after,move_min,frozen,chilled,displacement,notes"
            : "mode,path,branch,level,target_hp,moving,trial,hits,critical_hits,damage,elapsed_s,ttk_from_first_hit_s,dps,player_hp,player_speed,enemy_speed,start_distance,end_distance,notes");
        damage = hits = criticalHits = 0;
        damageEvent = typeof(EnemyHealth).GetEvent("DamageApplied", BindingFlags.Static | BindingFlags.NonPublic);
        damageHandler = OnDamage;
        damageEvent.GetAddMethod(true).Invoke(null, new object[] { damageHandler });
        deadline = EditorApplication.timeSinceStartup + 900;
        routine = survivalOnly ? RunSurvival() : skillsOnly ? RunSkills() : Run();
        EditorApplication.update += Tick;
    }

    private static void ApplyProposedBaseHealthAndSpeed()
    {
        var progression = Object.FindFirstObjectByType<CharacterProgressionTest>();
        if (progression == null) throw new Exception("Missing trial progression.");
        var gun = (GunSkillTestArena)Get(progression, "gun");
        var melee = (MeleeController)Get(progression, "melee");
        var mage = (MageCombat)Get(progression, "mage");
        var gunHealth = gun.GetComponentInChildren<PlayerHealth>();
        Set(gunHealth, "maxHealth", 100);
        Set(gunHealth, "currentHealth", 100);
        Set(melee, "integratedMaximumHealth", 110);
        Set(melee, "playerDummyHp", 110f);
        Set(melee, "freeMoveSpeed", 4.2f);
        PlayerHealth health = mage.GetComponent<PlayerHealth>();
        Set(health, "maxHealth", 90);
        Set(health, "currentHealth", 90);
        Set(progression, "appliedHealthBonus", 0);
        Call(progression, "RefreshLevelStats");
    }

    private static void OnDamage(EnemyHealth enemy, int amount, bool critical)
    {
        if (watchedGroup != null && watchedGroup.Contains(enemy))
        {
            areaDamage += amount;
            damagedGroup.Add(enemy);
            groupHitEvents++;
        }
        if (enemy != watchedTarget) return;
        damage += amount;
        hits++;
        if (critical) criticalHits++;
        if (firstHit < 0f) firstHit = Time.time;
        lastHit = Time.time;
    }

    private static void Tick()
    {
        try
        {
            if (!EditorApplication.isPlaying) throw new Exception("Play Mode stopped before measurement.");
            if (EditorApplication.timeSinceStartup > deadline) throw new Exception("Measurement timeout.");
            if (!routine.MoveNext()) Finish(null);
        }
        catch (Exception error) { Finish(error); }
    }

    private static void Finish(Exception error)
    {
        EditorApplication.update -= Tick;
        if (damageEvent != null && damageHandler != null)
            damageEvent.GetRemoveMethod(true).Invoke(null, new object[] { damageHandler });
        watchedTarget = null;
        watchedGroup = null;
        CombatBalanceTrialSettings.Proposed = false;
        CombatBalanceTrialSettings.Intermediate = false;
        if (error != null) rows.Add("FAIL," + error.Message.Replace(',', ';'));
        string path = OutputPath();
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllLines(path, rows);
        if (error == null) Debug.Log("Combat balance measurement written: " + path);
        else Debug.LogError("Combat balance measurement failed: " + error);
        EditorApplication.isPlaying = false;
    }

    private static IEnumerator Run()
    {
        // Gun's unselected pistol at level 1, then every selectable branch.
        var builds = new (int path, int branch, string name)[]
        {
            (0, -1, "Pistol"),
            (0, 0, "Shotgun"), (0, 1, "SMG"), (0, 2, "Rocket"),
            (1, 0, "Assassin"), (1, 1, "DaoWarrior"), (1, 2, "QiSwordsman"),
            (2, 0, "Fire"), (2, 1, "Ice"), (2, 2, "Light"), (2, 3, "Dark")
        };
        int[] levels = { 1, 4, 15, 28, 40, 50 };
        Time.timeScale = meleeOnly ? 1f : 3f;
        for (int buildIndex = 0; buildIndex < builds.Length; buildIndex++)
        {
            if (lightOnly && builds[buildIndex].name != "Light") continue;
            if (!string.IsNullOrEmpty(branchFilter) && builds[buildIndex].name != branchFilter) continue;
            if (meleeOnly && builds[buildIndex].path != 1) continue;
            if (rangedOnly && builds[buildIndex].path == 1) continue;
            if (buildIndex > 0)
            {
                EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/CombatBalanceTest.unity",
                    new LoadSceneParameters(LoadSceneMode.Single));
                Time.timeScale = meleeOnly ? 1f : 3f;
                var freshGun = Object.FindFirstObjectByType<GunSkillTestArena>(FindObjectsInactive.Include);
                Set(freshGun, "autoFire", false);
                freshGun.GetComponentInChildren<PlayerHealth>(true).SetDamageEnabled(false);
            }
            UnityEngine.Random.InitState(1200 + buildIndex);
            for (int frame = 0; frame < 4; frame++) yield return null;
            if (proposed) ApplyProposedBaseHealthAndSpeed();
            var progression = Object.FindFirstObjectByType<CharacterProgressionTest>();
            var experience = progression.GetComponent<MageExperience>();
            if (experience.Level != 1) throw new Exception("Level advanced before controlled build " + buildIndex);
            var build = builds[buildIndex];
            foreach (int level in levels)
            {
                if (!MatchesLevel(level)) continue;
                if (build.branch < 0 && level > 1) break;
                if (build.path != 0 && level == 1) continue; // path choice is available at level 4
                AdvanceToLevel(progression, experience, build.path, build.branch, level);
                DisableCombat(progression);
                foreach (int targetHp in new[] { 50, 100 })
                {
                    if (targetHpFilter != 0 && targetHp != targetHpFilter) continue;
                    foreach (bool moving in new[] { false, true })
                    {
                        if (movingOnly && !moving) continue;
                        for (int trial = 1; trial <= 2; trial++)
                        {
                            IEnumerator sample = Measure(progression, experience, build.path, build.name,
                                level, targetHp, moving, trial);
                            while (sample.MoveNext()) yield return null;
                        }
                    }
                }
            }
        }
    }

    private static IEnumerator RunSkills()
    {
        var builds = new (int path, int branch, string name)[]
        {
            (0, 0, "Shotgun"), (0, 1, "SMG"), (0, 2, "Rocket"),
            (1, 0, "Assassin"), (1, 1, "DaoWarrior"), (1, 2, "QiSwordsman"),
            (2, 0, "Fire"), (2, 1, "Ice"), (2, 2, "Light"), (2, 3, "Dark")
        };
        for (int buildIndex = 0; buildIndex < builds.Length; buildIndex++)
        {
            var build = builds[buildIndex];
            if (meleeOnly && build.path != 1) continue;
            if (!string.IsNullOrEmpty(branchFilter) && build.name != branchFilter) continue;
            if (rangedOnly && build.path == 1) continue;
            if (ultimateOnly && build.path != 0) continue;
            EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/CombatBalanceTest.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            Time.timeScale = build.path == 1 ? 1f : 3f;
            var freshGun = Object.FindFirstObjectByType<GunSkillTestArena>(FindObjectsInactive.Include);
            Set(freshGun, "autoFire", false);
            freshGun.GetComponentInChildren<PlayerHealth>(true).SetDamageEnabled(false);
            UnityEngine.Random.InitState(1201 + buildIndex);
            for (int frame = 0; frame < 4; frame++) yield return null;
            if (proposed) ApplyProposedBaseHealthAndSpeed();
            var progression = Object.FindFirstObjectByType<CharacterProgressionTest>();
            var experience = progression.GetComponent<MageExperience>();
            if (experience.Level != 1) throw new Exception("Unexpected skill build level " + experience.Level);
            foreach (int level in ultimateOnly ? new[] { 40 } : new[] { 15, 28, 40, 50 })
            {
                if (!MatchesLevel(level)) continue;
                AdvanceToLevel(progression, experience, build.path, build.branch, level);
                DisableCombat(progression);
                for (int frame = 0; frame < 2; frame++) yield return null;
                int[] slots = level == 50 ? new[] { 0, 1, 2 } : new[] { level == 15 ? 0 : level == 28 ? 1 : 2 };
                foreach (int slot in slots)
                {
                    if (ultimateOnly)
                    {
                        foreach (int selectedChoice in otherUltimatesOnly ? new[] { 1, 3 } : new[] { -1 })
                        {
                            forcedUltimateChoice = selectedChoice;
                            for (int trial = 1; trial <= 2; trial++)
                            {
                                IEnumerator sample = MeasureSkillGroups(progression, experience, build.path, build.name,
                                    level, 2, 100, false, trial);
                                while (sample.MoveNext()) yield return null;
                            }
                        }
                        continue;
                    }
                    if (level == 50)
                    {
                        int trials = repeatMultiTarget ? 2 : 1;
                        for (int trial = 1; trial <= trials; trial++)
                        {
                            IEnumerator sample = MeasureSkillGroups(progression, experience, build.path, build.name,
                                level, slot, 100, false, trial);
                            while (sample.MoveNext()) yield return null;
                        }
                        continue;
                    }
                    foreach (int targetHp in new[] { 50, 100 })
                    {
                        if (targetHpFilter != 0 && targetHp != targetHpFilter) continue;
                        foreach (bool moving in new[] { false, true })
                        {
                            if (movingOnly && !moving) continue;
                            for (int trial = 1; trial <= 2; trial++)
                            {
                                IEnumerator sample = MeasureSkillGroups(progression, experience, build.path, build.name,
                                    level, slot, targetHp, moving, trial);
                                while (sample.MoveNext()) yield return null;
                            }
                        }
                    }
                }
            }
        }
    }

    private static IEnumerator RunSurvival()
    {
        var builds = new (int path, int branch, string name)[]
        {
            (0, 1, "SMG"), (1, 2, "QiSwordsman"), (2, 2, "Light")
        };
        Time.timeScale = 1f;
        for (int buildIndex = 0; buildIndex < builds.Length; buildIndex++)
        {
            EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/CombatBalanceTest.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            Time.timeScale = 1f;
            for (int frame = 0; frame < 4; frame++) yield return null;
            var progression = Object.FindFirstObjectByType<CharacterProgressionTest>();
            var experience = progression.GetComponent<MageExperience>();
            var gun = (GunSkillTestArena)Get(progression, "gun");
            var melee = (MeleeController)Get(progression, "melee");
            var mage = (MageCombat)Get(progression, "mage");
            if (proposed) ApplyProposedBaseHealthAndSpeed();
            AdvanceToLevel(progression, experience, builds[buildIndex].path,
                builds[buildIndex].branch, 1);
            foreach (int level in new[] { 15, 50 })
            {
                if (!MatchesLevel(level)) continue;
                AdvanceToLevel(progression, experience, builds[buildIndex].path,
                    builds[buildIndex].branch, level);
                DisableCombat(progression);
                foreach (int groupSize in groupSizes)
                {
                    IEnumerator sample = MeasureSurvival(progression, experience, gun, melee, mage,
                        builds[buildIndex].path, builds[buildIndex].branch, builds[buildIndex].name,
                        level, groupSize);
                    while (sample.MoveNext()) yield return null;
                }
            }
        }
    }

    private static IEnumerator MeasureSurvival(CharacterProgressionTest progression, MageExperience experience,
        GunSkillTestArena gun, MeleeController melee, MageCombat mage, int path, int branch, string build,
        int level, int groupSize)
    {
        Time.timeScale = 1f;
        experience.SetLevelLimit(level);
        experience.SetExperienceMultiplier(0f);
        Set(progression, "gameOver", false);
        Set(progression, "choosing", false);
        Set(progression, "targetMode", Enum.Parse(Get(progression, "targetMode").GetType(), "Dummies"));
        Set(progression, "targetsMove", true);
        Set(progression, "sturdyTargets", true);
        Call(progression, "ResetPracticeTargets");
        EnemyHealth[] targets = path == 0 ? (EnemyHealth[])Get(gun, "targets")
            : (EnemyHealth[])Get(progression, "liveTargets");
        if (targets.Length < groupSize) throw new InvalidOperationException("Transient target pool did not reach 12.");

        Transform actor = path == 0 ? gun.GetComponentInChildren<PlayerHealth>().transform
            : path == 1 ? (Transform)Get(progression, "meleeTarget") : mage.transform;
        Vector3 playerPosition = path == 1 ? (Vector3)Property(melee, "IntegratedGround") : actor.position;
        int[] startingHp = new int[groupSize];
        for (int index = 0; index < targets.Length; index++)
        {
            EnemyHealth enemy = targets[index];
            if (enemy == null) continue;
            bool active = index < groupSize;
            enemy.gameObject.SetActive(true);
            enemy.InitializeHealth(100);
            var movement = enemy.GetComponent<EnemyController>();
            movement.SetTarget(actor);
            movement.enabled = active;
            movement.SetStopDistance(0f);
            var growth = enemy.GetComponent<EnemyGrowth>();
            if (growth != null) growth.enabled = false;
            if (!active)
            {
                enemy.transform.position = playerPosition + Vector3.right * (1000f + index * 10f);
                continue;
            }
            float angle = index * Mathf.PI * 2f / groupSize;
            enemy.transform.position = playerPosition + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * 4.5f;
            startingHp[index] = enemy.CurrentHealth;
        }

        PlayerHealth health = path == 0 ? gun.GetComponentInChildren<PlayerHealth>() : mage.GetComponent<PlayerHealth>();
        if (path != 1)
        {
            health.RestoreFullHealth();
            health.SetDamageEnabled(true);
        }
        else
        {
            Call(melee, "RestoreIntegratedHealth");
            melee.enabled = true;
            yield return null;
            melee.EnableFreePlay();
        }
        Set(gun, "autoFire", path == 0);
        if (path == 0)
        {
            var playerController = gun.GetComponentInChildren<PlayerController>();
            if (playerController != null) playerController.enabled = false;
            var aim = (WeaponAim)Get(gun, "weaponAim");
            aim.enabled = false;
            aim.transform.right = Vector3.right;
            Set(gun, "lastAimPoint", (Vector2)actor.position + Vector2.right * 8f);
        }
        else if (path == 2)
        {
            var playerController = mage.GetComponent<PlayerController>();
            if (playerController != null) playerController.enabled = false;
            var aim = mage.GetComponent<MageAim>();
            aim.enabled = false;
            Set(aim, "gameplayCamera", null);
            Set(mage, "nextAttack", 0f);
            mage.enabled = true;
        }
        else
        {
            Set(melee, "basicCasting", false);
            Set(melee, "freeCasting", false);
            Set(melee, "nextIntegratedDamage", 0f);
        }

        watchedTarget = null;
        watchedGroup = new HashSet<EnemyHealth>();
        for (int index = 0; index < groupSize; index++) watchedGroup.Add(targets[index]);
        damagedGroup.Clear();
        groupHitEvents = 0;
        areaDamage = damage = hits = criticalHits = 0;
        int hpBefore = path == 1 ? (int)Property(melee, "IntegratedHealth") : health.CurrentHealth;
        float started = Time.time;
        const float duration = 10f;
        while (Time.time - started < duration && (path == 1 ? (int)Property(melee, "IntegratedHealth") : health.CurrentHealth) > 0
            && HasLivingTarget(targets, groupSize))
            yield return null;
        float alive = Time.time - started;
        int hpAfter = path == 1 ? (int)Property(melee, "IntegratedHealth") : health.CurrentHealth;
        int defeated = 0;
        foreach (EnemyHealth enemy in watchedGroup)
        {
            if (enemy == null || enemy.CurrentHealth <= 0) defeated++;
        }
        string outcome = hpAfter <= 0 ? "game_over" : defeated == groupSize ? "cleared" : "survived_window";
        rows.Add(string.Join(",", ConfigLabel(), path == 0 ? "Gun" : path == 1 ? "Melee" : "Mage",
            build, level.ToString(), groupSize.ToString(), F(duration), F(alive), hpBefore.ToString(), hpAfter.ToString(),
            (hpBefore - hpAfter).ToString(), areaDamage.ToString(), groupHitEvents.ToString(),
            damagedGroup.Count.ToString(), defeated.ToString(), outcome));
        watchedGroup = null;
        DisableCombat(progression);
        Time.timeScale = 1f;
        Call(progression, "ResetPracticeTargets");
        if (rows.Count % 12 == 0)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(OutputPath()));
            File.WriteAllLines(OutputPath(), rows);
        }
    }

    private static IEnumerator MeasureSkillGroups(CharacterProgressionTest progression, MageExperience experience,
        int path, string branch, int level, int slot, int targetHp, bool moving, int trial)
    {
        foreach (int groupSize in groupSizes)
        {
            IEnumerator sample = MeasureSkill(progression, experience, path, branch, level, slot,
                targetHp, moving, trial, groupSize);
            while (sample.MoveNext()) yield return null;
        }
    }

    private static IEnumerator MeasureSkill(CharacterProgressionTest progression, MageExperience experience,
        int path, string branch, int level, int slot, int targetHp, bool moving, int trial, int groupSize)
    {
        DisableCombat(progression);
        experience.SetLevelLimit(level);
        Set(progression, "targetsMove", moving);
        Set(progression, "sturdyTargets", targetHp == 100);
        Call(progression, "ResetPracticeTargets");
        var gun = (GunSkillTestArena)Get(progression, "gun");
        var melee = (MeleeController)Get(progression, "melee");
        var mage = (MageCombat)Get(progression, "mage");
        EnemyHealth[] targets = path == 0 ? (EnemyHealth[])Get(gun, "targets")
            : (EnemyHealth[])Get(progression, "liveTargets");
        if (targets.Length < 3 || targets[0] == null) throw new Exception("Missing skill targets for " + branch);
        if (groupSize > targets.Length)
            throw new InvalidOperationException("Requested group exceeds the integrated test target pool: " + targets.Length);
        Vector3 origin = path == 0 ? gun.GetComponentInChildren<PlayerHealth>().transform.position
            : path == 1 ? (Vector3)Property(melee, "IntegratedGround") : mage.transform.position;
        Transform actorTarget = path == 0 ? gun.GetComponentInChildren<PlayerHealth>().transform
            : path == 1 ? ((Animator)Get(melee, "swordsman")).transform : mage.transform;
        float range = path == 1 ? 1.1f : path == 2 ? 2f : 2.5f;
        Vector3 center = origin + Vector3.right * range;
        for (int index = groupSize; index < targets.Length; index++)
        {
            EnemyHealth enemy = targets[index];
            if (enemy == null) continue;
            enemy.gameObject.SetActive(true);
            enemy.transform.position = center + Vector3.right * (1000f + index * 10f);
            enemy.InitializeHealth(targetHp);
            var movement = enemy.GetComponent<EnemyController>();
            movement.SetTarget(actorTarget);
            movement.enabled = false;
            var growth = enemy.GetComponent<EnemyGrowth>();
            if (growth != null) growth.enabled = false;
        }
        for (int index = 0; index < groupSize; index++)
        {
            EnemyHealth enemy = targets[index];
            enemy.gameObject.SetActive(true);
            float angle = index * Mathf.PI * 2f / groupSize;
            enemy.transform.position = center + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * .32f;
            enemy.InitializeHealth(targetHp);
            var movement = enemy.GetComponent<EnemyController>();
            movement.SetTarget(actorTarget);
            movement.enabled = moving;
            var growth = enemy.GetComponent<EnemyGrowth>();
            if (growth != null) growth.enabled = false;
        }
        var target = targets[0];
        var playerHealth = path == 0 ? gun.GetComponentInChildren<PlayerHealth>() : mage.GetComponent<PlayerHealth>();
        if (path == 0)
        {
            playerHealth.RestoreFullHealth();
            playerHealth.SetDamageEnabled(false);
            var aim = (WeaponAim)Get(gun, "weaponAim");
            aim.enabled = false;
            aim.transform.right = Vector3.right;
            Set(gun, "lastAimPoint", (Vector2)center);
            Call(Get(gun, "level11"), "ResetEffects", true);
            Call(Get(gun, "coreTwo"), "ResetEffects");
            Call(Get(gun, "ultimate"), "ResetEffects");
        }
        else if (path == 1)
        {
            Call(melee, "RestoreIntegratedHealth");
            Set(melee, "nextIntegratedDamage", float.PositiveInfinity);
            Set(melee, "playerDummyHp", (float)(int)Property(melee, "IntegratedMaximumHealth") - 20f);
            Set(melee, "basicCasting", false);
            Set(melee, "freeCasting", false);
            Set(melee, "clock", 0f);
            Set(melee, "hold", 0f);
            Call(melee, "ResetTrainingCast");
            melee.enabled = true;
            yield return null; // Let Start initialize the animator and audio source.
            melee.EnableFreePlay();
            var camera = (Camera)Get(melee, "previewCamera");
            if (camera != null && Mouse.current != null)
            {
                Vector3 screen = camera.WorldToScreenPoint(center);
                Mouse.current.WarpCursorPosition(new Vector2(screen.x, screen.y));
            }
        }
        else
        {
            mage.StopAllCoroutines();
            mage.ResetPreviewElement();
            mage.ResetPreviewStarter();
            var aim = mage.GetComponent<MageAim>();
            aim.enabled = false;
            Set(aim, "gameplayCamera", null);
            playerHealth.RestoreFullHealth();
            Set(playerHealth, "currentHealth", Mathf.Max(1, playerHealth.MaxHealth - 25));
            playerHealth.SetDamageEnabled(false);
            var starterCooldowns = (float[])Get(mage, "integratedStarterCooldowns");
            Array.Clear(starterCooldowns, 0, starterCooldowns.Length);
            Call(mage.GetComponent<MageUltimate>(), "ResetPreviewUltimate");
            Set(mage, "nextAttack", float.PositiveInfinity);
        }
        var nextCast = (float[])Get(progression, "nextCast");
        nextCast[slot] = 0f;
        if (path == 0 && slot == 2 && (turretOnly || forcedUltimateChoice >= 0))
        {
            int selected = turretOnly ? 2 : forcedUltimateChoice;
            ((int[])Get(progression, "skills"))[slot] = selected;
            ((string[])Get(progression, "skillNames"))[slot] =
                new[] { "Lốc lửa", "Mưa thiên thạch", "Pháo đài cơ động", "Lồng đạn Hexcore" }[selected];
        }
        int choice = ((int[])Get(progression, "skills"))[slot];
        string skillName = ((string[])Get(progression, "skillNames"))[slot].Replace(',', ';');
        int hpBefore = path == 1 ? (int)Property(melee, "IntegratedHealth") : playerHealth.CurrentHealth;
        watchedTarget = target;
        watchedGroup = new HashSet<EnemyHealth>();
        for (int index = 0; index < groupSize; index++) watchedGroup.Add(targets[index]);
        damagedGroup.Clear();
        areaDamage = damage = hits = criticalHits = 0;
        firstHit = -1f;
        float moveMin = 1f;
        bool frozen = false, chilled = false;
        Vector3 startingPosition = target.transform.position;
        if (path == 1) melee.enabled = true;
        if (path == 2) mage.enabled = true;
        float started = Time.time;
        bool cast = (bool)Call(progression, "TryCast", slot);
        float cooldown = 0f;
        if (cast)
        {
            if (path == 2)
                cooldown = slot == 2 ? mage.GetComponent<MageUltimate>().Remaining
                    : (float)Call(mage, "IntegratedStarterRemaining", choice);
            else if (path == 0 && slot == 2)
            {
                object ultimate = Get(gun, "ultimate");
                cooldown = Mathf.Max((float)Property(ultimate, "CooldownLeft"),
                    (float)Property(ultimate, "TornadoRechargeLeft"));
            }
            else cooldown = Mathf.Max(0f, nextCast[slot] - Time.time);
        }
        float window = slot == 2 ? 6f : 4f;
        while (cast && Time.time - started < window)
        {
            var status = target != null ? target.GetComponent<MageEnemyStatus>() : null;
            if (status != null && target.CurrentHealth > 0)
            {
                moveMin = Mathf.Min(moveMin, status.MoveMultiplier);
                frozen |= status.IsFrozen;
                chilled |= status.IsChilled;
            }
            yield return null;
        }
        int hpAfter = path == 1 ? (int)Property(melee, "IntegratedHealth") : playerHealth.CurrentHealth;
        float displacement = target != null ? Vector3.Distance(startingPosition, target.transform.position) : 0f;
        int groupKills = 0;
        foreach (EnemyHealth enemy in watchedGroup)
            if (enemy != null && enemy.CurrentHealth <= 0) groupKills++;
        rows.Add(string.Join(",", ConfigLabel(), path == 0 ? "Gun" : path == 1 ? "Melee" : "Mage",
            branch, level.ToString(), "QER"[slot].ToString(), skillName, targetHp.ToString(), moving ? "true" : "false", groupSize.ToString(),
            trial.ToString(), cast ? "true" : "false", hits.ToString(), criticalHits.ToString(), damage.ToString(),
            areaDamage.ToString(), damagedGroup.Count.ToString(), groupKills.ToString(), F(Time.time - started), F(cooldown),
            hpBefore.ToString(), hpAfter.ToString(), F(moveMin), frozen ? "true" : "false",
            chilled ? "true" : "false", F(displacement), target != null && target.CurrentHealth <= 0 ? "killed" : "survived"));
        watchedTarget = null;
        watchedGroup = null;
        DisableCombat(progression);
        if (rows.Count % 25 == 0)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(OutputPath()));
            File.WriteAllLines(OutputPath(), rows);
        }
    }

    private static void AdvanceToLevel(CharacterProgressionTest progression, MageExperience experience,
        int path, int branch, int targetLevel)
    {
        experience.SetLevelLimit(50);
        while (experience.Level < targetLevel)
        {
            // Keep the requested level exact; Mage's bonus multiplier is recorded separately.
            experience.SetExperienceMultiplier(1f);
            int needed = experience.ExperienceToNextLevel - experience.CurrentExperience;
            experience.AddExperience(Mathf.Max(1, needed));
            while ((bool)Get(progression, "choosing"))
            {
                string stage = Get(progression, "stage").ToString();
                int choice = stage == "Branch"
                    ? Get(progression, "chosenPath") == null ? path : branch
                    : 0;
                IList cards = (IList)Get(progression, "cards");
                object selected = null;
                foreach (object card in cards)
                    if ((int)Get(card, "Choice") == choice) { selected = card; break; }
                if (selected == null) selected = cards[0];
                Call(progression, "Choose", selected);
            }
        }
        if (experience.Level != targetLevel) throw new Exception("Wrong level " + experience.Level + " / " + targetLevel);
    }

    private static void DisableCombat(CharacterProgressionTest progression)
    {
        var gun = (GunSkillTestArena)Get(progression, "gun");
        Set(gun, "autoFire", false);
        var melee = (MeleeController)Get(progression, "melee");
        var mage = (MageCombat)Get(progression, "mage");
        melee.enabled = false;
        mage.enabled = false;
    }

    private static IEnumerator Measure(CharacterProgressionTest progression, MageExperience experience,
        int path, string branch, int level, int targetHp, bool moving, int trial)
    {
        DisableCombat(progression);
        experience.SetLevelLimit(level); // a killed target cannot advance the controlled level
        Set(progression, "targetsMove", moving);
        Set(progression, "sturdyTargets", targetHp == 100);
        Call(progression, "ResetPracticeTargets");
        EnemyHealth[] targets = path == 0
            ? (EnemyHealth[])Get(Get(progression, "gun"), "targets")
            : (EnemyHealth[])Get(progression, "liveTargets");
        if (targets[0] == null) throw new Exception("Missing target for " + branch);
        for (int index = 1; index < targets.Length; index++)
            if (targets[index] != null) targets[index].gameObject.SetActive(false);
        EnemyHealth target = targets[0];
        var gun = (GunSkillTestArena)Get(progression, "gun");
        var melee = (MeleeController)Get(progression, "melee");
        var mage = (MageCombat)Get(progression, "mage");
        Vector3 actorPosition = path == 0 ? gun.GetComponentInChildren<PlayerHealth>().transform.position
            : path == 1 ? (Vector3)Property(melee, "IntegratedGround") : mage.transform.position;
        Transform actorTarget = path == 0 ? gun.GetComponentInChildren<PlayerHealth>().transform
            : path == 1 ? ((Animator)Get(melee, "swordsman")).transform : mage.transform;
        target.transform.position = actorPosition + Vector3.right *
            (path == 1 ? 1.1f : branch == "Light" ? 7f : path == 2 ? 2.5f : 2f);
        target.InitializeHealth(targetHp);
        var movement = target.GetComponent<EnemyController>();
        movement.SetTarget(actorTarget);
        movement.enabled = moving;
        var growth = target.GetComponent<EnemyGrowth>();
        if (growth != null) growth.enabled = false;
        if (path == 0)
        {
            var health = gun.GetComponentInChildren<PlayerHealth>();
            health.RestoreFullHealth();
            health.SetDamageEnabled(false);
            var aim = (WeaponAim)Get(gun, "weaponAim");
            aim.enabled = false;
            aim.transform.right = Vector3.right;
            Set(gun, "lastAimPoint", (Vector2)target.transform.position);
            Call(Get(gun, "weapon"), "ResetShots");
        }
        else if (path == 1)
        {
            Call(melee, "RestoreIntegratedHealth");
            Set(melee, "nextIntegratedDamage", float.PositiveInfinity);
            Set(melee, "basicCasting", false);
            Set(melee, "freeCasting", false);
            Set(melee, "clock", 0f);
            Set(melee, "hold", 0f);
            Call(melee, "ResetTrainingCast");
        }
        else
        {
            var aim = mage.GetComponent<MageAim>();
            aim.enabled = false;
            Set(aim, "gameplayCamera", null);
            mage.ResetPreviewElement();
            mage.GetComponent<PlayerHealth>().RestoreFullHealth();
            mage.GetComponent<PlayerHealth>().SetDamageEnabled(false);
        }
        int startingHp = path == 0 ? gun.GetComponentInChildren<PlayerHealth>().MaxHealth
            : path == 1 ? (int)Get(melee, "integratedMaximumHealth") : mage.GetComponent<PlayerHealth>().MaxHealth;
        float speed = (path == 1 ? (float)Get(melee, "freeMoveSpeed")
            : (float)Get((path == 0 ? gun.GetComponentInChildren<PlayerController>() : mage.GetComponent<PlayerController>()),
                "moveSpeed")) * (float)Property(progression, "MoveSpeedMultiplier");
        watchedTarget = target;
        damage = hits = criticalHits = 0;
        firstHit = -1f;
        if (path == 0) Set(gun, "autoFire", true);
        else if (path == 1) melee.enabled = true;
        else mage.enabled = true;
        float started = Time.time;
        float startDistance = Vector3.Distance(target.transform.position, actorTarget.position);
        float limit = targetHp == 50 ? 10f : 18f;
        while (target != null && target.CurrentHealth > 0 && Time.time - started < limit)
            yield return null;
        float elapsed = Time.time - started;
        bool killed = target != null && target.CurrentHealth <= 0;
        float endDistance = target != null ? Vector3.Distance(target.transform.position, actorTarget.position) : -1f;
        rows.Add(string.Join(",", ConfigLabel(), path == 0 ? "Gun" : path == 1 ? "Melee" : "Mage",
            branch, level.ToString(), targetHp.ToString(), moving ? "true" : "false", trial.ToString(),
            hits.ToString(), criticalHits.ToString(), damage.ToString(), F(elapsed),
            F(firstHit < 0f ? -1f : lastHit - firstHit), F(damage / Mathf.Max(.01f, elapsed)),
            startingHp.ToString(), F(speed), F(movement.MoveSpeed), F(startDistance), F(endDistance),
            killed ? "killed" : "timeout"));
        watchedTarget = null;
        DisableCombat(progression);
        if (rows.Count % 25 == 0)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(OutputPath()));
            File.WriteAllLines(OutputPath(), rows);
        }
    }

    private static string OutputPath() => "docs/balancing/evidence/CombatBalance_" +
        (intermediate ? "C" : proposed ? "proposed" : "baseline") +
        (string.IsNullOrEmpty(branchFilter) ? "" : "_focused_" + branchFilter) +
        (movingOnly ? "_moving" : "") +
        (string.IsNullOrEmpty(levelFilter) ? "" : "_L" + levelFilter.Replace(',', '-')) +
        (targetHpFilter == 0 ? "" : "_HP" + targetHpFilter) +
        (groupSizes.Length > 1 ? "_multitarget" : "") +
        (survivalOnly ? "_survival_representatives" : skillsOnly ? otherUltimatesOnly ? "_gun_other_ultimates" : turretOnly ? "_gun_turret_cooldown" : ultimateOnly ? "_gun_r_cooldown" : meleeOnly ? "_melee_skills" : rangedOnly ? "_ranged_skills" : "_skills" : lightOnly ? "_light" : meleeOnly ? "_melee" : rangedOnly ? "_ranged" : "") +
        (repeatMultiTarget ? "_repeat" : "") + ".csv";

    private static bool MatchesLevel(int level) => string.IsNullOrEmpty(levelFilter) ||
        Array.IndexOf(levelFilter.Split(','), level.ToString()) >= 0;

    private static string ConfigLabel() => intermediate ? "C" : proposed ? "proposed" : "baseline";

    private static int[] ParseGroupSizes(string value)
    {
        var parsed = new List<int>();
        foreach (string token in value.Split(','))
            if (int.TryParse(token, out int size) && size >= 3 && size <= 8) parsed.Add(size);
        return parsed.Count == 0 ? new[] { 3 } : parsed.ToArray();
    }

    private static bool HasLivingTarget(EnemyHealth[] targets, int count)
    {
        for (int index = 0; index < count; index++)
            if (targets[index] != null && targets[index].CurrentHealth > 0) return true;
        return false;
    }

    private static object Property(object target, string name) =>
        target.GetType().GetProperty(name, InstanceFields)?.GetValue(target)
        ?? throw new MissingMemberException(target.GetType().Name, name);

    private static object Call(object target, string name, params object[] args)
    {
        MethodInfo method = target.GetType().GetMethod(name, InstanceFields);
        if (method == null) throw new MissingMethodException(target.GetType().Name, name);
        try { return method.Invoke(target, args); }
        catch (TargetInvocationException error) { throw error.InnerException ?? error; }
    }

    private static string F(float value) => value.ToString("0.###", CultureInfo.InvariantCulture);

    private static object Get(object target, string name)
    {
        FieldInfo field = target.GetType().GetField(name, InstanceFields);
        if (field == null) throw new MissingFieldException(target.GetType().Name, name);
        return field.GetValue(target);
    }

    private static void Set(object target, string name, object value)
    {
        FieldInfo field = target.GetType().GetField(name, InstanceFields);
        if (field == null) throw new MissingFieldException(target.GetType().Name, name);
        field.SetValue(target, value);
    }
}
