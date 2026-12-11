#if UNITY_EDITOR
using System.Collections;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class BalancingTestCharacterIntegrationSetup
{
    private const string TestPath = "Assets/Scenes/BalancingTest.unity";
    private const string ReferencePath = "Assets/Scenes/CharacterProgressionTest.unity";
    private static bool timerPauseSmokePending;
    private static bool timerPauseWasPaused;
    private static double timerPauseStartedAt;
    private static float timerPauseRemainingBefore;
    private static WaveManager timerPauseWave;
    private static CharacterProgressionTest timerPauseProgression;
    private static bool selectedRestartSmokePending;
    private static double selectedRestartDeadline;
    private static bool mageSkillSmokePending;
    private static double mageSkillSmokeDeadline;
    private static CharacterProgressionTest mageSkillSmokeProgression;
    private static MageUltimate mageSkillSmokeUltimate;
    private static bool mageSkillSmokeQ, mageSkillSmokeE, mageSkillSmokeR;
    private static float mageSkillSmokeQCooldown, mageSkillSmokeECooldown;

    [MenuItem("Tools/Brotato/Run Balancing Test Mage QER Input Event Smoke (Play Mode)")]
    private static void RunMageQerInputEventSmoke()
    {
        if (!EditorApplication.isPlaying || SceneManager.GetActiveScene().name != "BalancingTest")
        {
            Debug.LogError("Lệnh này chỉ dùng trong BalancingTest Play Mode.");
            return;
        }

        CharacterProgressionTest progression = Object.FindFirstObjectByType<CharacterProgressionTest>();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        FieldInfo pathField = typeof(CharacterProgressionTest).GetField("chosenPath", flags);
        FieldInfo skillsField = typeof(CharacterProgressionTest).GetField("skills", flags);
        FieldInfo mageField = typeof(CharacterProgressionTest).GetField("mage", flags);
        FieldInfo ultimateField = typeof(CharacterProgressionTest).GetField("mageUltimate", flags);
        MethodInfo updateMethod = typeof(CharacterProgressionTest).GetMethod("Update", flags);
        if (progression == null || pathField?.GetValue(progression)?.ToString() != "Mage" ||
            skillsField?.GetValue(progression) is not int[] skills || skills.Length < 3 ||
            skills[0] < 0 || skills[1] < 0 || skills[2] < 0 || updateMethod == null ||
            mageField?.GetValue(progression) is not MageCombat mage ||
            ultimateField?.GetValue(progression) is not MageUltimate ultimate || Keyboard.current == null)
        {
            Debug.LogError("[Mage QER Input Event Smoke] BLOCKED: cần Mage Level 40, Q/E/R đã chọn, queue đóng và Keyboard.current.");
            return;
        }

        MethodInfo remainingMethod = typeof(MageCombat).GetMethod("IntegratedStarterRemaining", flags);
        PropertyInfo orbProperty = typeof(MageUltimate).GetProperty("IsChargingOrb", flags);
        if (remainingMethod == null || orbProperty == null)
        {
            Debug.LogError("[Mage QER Input Event Smoke] BLOCKED: không tìm thấy API cooldown hiện có.");
            return;
        }

        InputSettings.UpdateMode previousMode = InputSystem.settings.updateMode;
        float qBefore = (float)remainingMethod.Invoke(mage, new object[] { skills[0] });
        float eBefore = (float)remainingMethod.Invoke(mage, new object[] { skills[1] });
        try
        {
            InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
            SendKeyboardKey(Key.Q, progression, updateMethod);
            float qCooldown = (float)remainingMethod.Invoke(mage, new object[] { skills[0] }) - qBefore;
            SendKeyboardKey(Key.E, progression, updateMethod);
            float eCooldown = (float)remainingMethod.Invoke(mage, new object[] { skills[1] }) - eBefore;
            SendKeyboardKey(Key.R, progression, updateMethod);
            bool rAccepted = ultimate.Remaining > 0f || (bool)orbProperty.GetValue(ultimate);
            bool passed = qCooldown > 0f && eCooldown > 0f && rAccepted;
            Debug.Log($"[Mage QER Input Event Smoke] {(passed ? "PASS" : "FAIL")}; " +
                      $"QCooldown={qCooldown:0.00}; ECooldown={eCooldown:0.00}; " +
                      $"RRemaining={ultimate.Remaining:0.00}; ROrbCharging={(bool)orbProperty.GetValue(ultimate)}; " +
                      "synthetic Input System key-down events passed through CharacterProgressionTest.Update in Play Mode.");
        }
        finally
        {
            InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
            InputSystem.Update();
            InputSystem.settings.updateMode = previousMode;
        }
    }

    private static void SendKeyboardKey(Key key, CharacterProgressionTest progression, MethodInfo updateMethod)
    {
        Keyboard keyboard = Keyboard.current;
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
        InputSystem.Update();
        updateMethod.Invoke(progression, null);
        InputSystem.QueueStateEvent(keyboard, new KeyboardState());
        InputSystem.Update();
    }

    [MenuItem("Tools/Brotato/Run Balancing Test Upgrade Timer Pause Smoke (Play Mode)")]
    private static void RunUpgradeTimerPauseSmoke()
    {
        if (!EditorApplication.isPlaying || SceneManager.GetActiveScene().name != "BalancingTest")
        {
            Debug.LogError("Lệnh này chỉ dùng trong BalancingTest Play Mode.");
            return;
        }

        timerPauseProgression = Object.FindFirstObjectByType<CharacterProgressionTest>();
        MageExperience experience = timerPauseProgression != null
            ? timerPauseProgression.GetComponent<MageExperience>() : null;
        timerPauseWave = Object.FindFirstObjectByType<WaveManager>();
        if (timerPauseProgression == null || experience == null || timerPauseWave == null)
        {
            Debug.LogError("Upgrade timer pause smoke thiếu progression hoặc WaveManager.");
            return;
        }

        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        FieldInfo choosingField = typeof(CharacterProgressionTest).GetField("choosing", flags);
        if (choosingField == null)
        {
            Debug.LogError("[Upgrade Timer Pause Smoke] FAIL: progression choice state unavailable.");
            return;
        }

        PlayerHealth selectedHealth = Object.FindFirstObjectByType<PlayerHealth>();
        if (selectedHealth != null) selectedHealth.SetDamageEnabled(false);
        int awards = 0;
        while (!(bool)choosingField.GetValue(timerPauseProgression) && awards < 1000 && experience.Level < experience.LevelLimit)
        {
            experience.AddExperience(1);
            awards++;
        }
        bool choosing = (bool)choosingField.GetValue(timerPauseProgression);
        timerPauseWasPaused = choosing && Time.timeScale == 0f;
        timerPauseRemainingBefore = timerPauseWave.RemainingTime;
        timerPauseStartedAt = EditorApplication.timeSinceStartup;
        timerPauseSmokePending = true;
        EditorApplication.update -= TickUpgradeTimerPauseSmoke;
        EditorApplication.update += TickUpgradeTimerPauseSmoke;
    }

    private static void TickUpgradeTimerPauseSmoke()
    {
        if (!timerPauseSmokePending) return;
        if (!EditorApplication.isPlaying || timerPauseWave == null || timerPauseProgression == null)
        {
            timerPauseSmokePending = false;
            EditorApplication.update -= TickUpgradeTimerPauseSmoke;
            Debug.LogError("[Upgrade Timer Pause Smoke] BLOCKED: Play Mode ended before measurement.");
            return;
        }
        if (EditorApplication.timeSinceStartup - timerPauseStartedAt < 1.25) return;

        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        FieldInfo choosingField = typeof(CharacterProgressionTest).GetField("choosing", flags);
        float remainingAfter = timerPauseWave.RemainingTime;
        bool choiceStillOpen = choosingField != null && (bool)choosingField.GetValue(timerPauseProgression);
        bool passed = timerPauseWasPaused && Time.timeScale == 0f && choiceStillOpen &&
                      Mathf.Abs(timerPauseRemainingBefore - remainingAfter) < .01f;
        timerPauseSmokePending = false;
        EditorApplication.update -= TickUpgradeTimerPauseSmoke;
        Debug.Log($"[Upgrade Timer Pause Smoke] {(passed ? "PASS" : "FAIL")}; " +
                  $"pausedAtChoice={timerPauseWasPaused}; choiceStillOpen={choiceStillOpen}; " +
                  $"timeScale={Time.timeScale:0.##}; remaining={timerPauseRemainingBefore:0.###}->{remainingAfter:0.###}; " +
                  "wait=1.25s editor real time; XP used to open choice was synthetic.");
    }

    [MenuItem("Tools/Brotato/Advance Balancing Test Progression to Level 15 (Play Mode)")]
    private static void AdvanceProgressionToLevel15()
    {
        AdvanceProgression(15);
    }

    [MenuItem("Tools/Brotato/Advance Balancing Test Progression to Level 40 (Play Mode)")]
    private static void AdvanceProgressionToLevel40()
    {
        AdvanceProgression(40);
    }

    [MenuItem("Tools/Brotato/Run Balancing Test Progression Choice Smoke (Play Mode)")]
    private static void RunProgressionChoiceSmoke()
    {
        if (!EditorApplication.isPlaying || SceneManager.GetActiveScene().name != "BalancingTest")
        {
            Debug.LogError("Lệnh này chỉ dùng trong BalancingTest Play Mode.");
            return;
        }

        CharacterProgressionTest progression = Object.FindFirstObjectByType<CharacterProgressionTest>();
        MageExperience experience = progression != null ? progression.GetComponent<MageExperience>() : null;
        if (progression == null || experience == null)
        {
            Debug.LogError("Không tìm thấy CharacterProgressionTest/MageExperience dùng chung trong BalancingTest.");
            return;
        }

        while (experience.Level < 40) experience.AddExperience(1);

        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        FieldInfo choosingField = typeof(CharacterProgressionTest).GetField("choosing", flags);
        FieldInfo levelField = typeof(CharacterProgressionTest).GetField("activeChoiceLevel", flags);
        FieldInfo stageField = typeof(CharacterProgressionTest).GetField("stage", flags);
        FieldInfo cardsField = typeof(CharacterProgressionTest).GetField("cards", flags);
        MethodInfo chooseMethod = typeof(CharacterProgressionTest).GetMethod("Choose", flags);
        if (choosingField == null || levelField == null || stageField == null || cardsField == null || chooseMethod == null)
        {
            Debug.LogError("Progression smoke không tìm thấy API lựa chọn hiện có.");
            return;
        }

        bool sawQ = false, sawE = false, sawR = false;
        bool pausedAtEveryChoice = true;
        int processedChoices = 0;
        while ((bool)choosingField.GetValue(progression) && processedChoices < 128)
        {
            pausedAtEveryChoice &= Time.timeScale == 0f;
            int level = (int)levelField.GetValue(progression);
            object stage = stageField.GetValue(progression);
            IList cards = cardsField.GetValue(progression) as IList;
            if (cards == null || cards.Count == 0)
            {
                Debug.LogError($"[Progression Choice Smoke] Level {level}, stage {stage} has no cards.");
                return;
            }

            if (level == 15 && stage.ToString() == "FirstCore") sawQ = true;
            if (level == 28 && stage.ToString() == "SecondCore") sawE = true;
            if (level == 40 && stage.ToString() == "Ultimate") sawR = true;
            if (level is 15 or 28 or 40)
            {
                string[] names = new string[cards.Count];
                for (int i = 0; i < cards.Count; i++)
                    names[i] = (string)cards[i].GetType().GetField("Name", flags).GetValue(cards[i]);
                Debug.Log($"[Progression Choice Smoke] Level {level} / {stage}; options: {string.Join(", ", names)}");
            }

            chooseMethod.Invoke(progression, new[] { cards[0] });
            processedChoices++;
        }

        int[] skills = (int[])typeof(CharacterProgressionTest).GetField("skills", flags).GetValue(progression);
        bool queueCleared = !(bool)choosingField.GetValue(progression) && Time.timeScale > 0f;
        bool passed = sawQ && sawE && sawR && skills[0] >= 0 && skills[1] >= 0 && skills[2] >= 0 &&
                      pausedAtEveryChoice && queueCleared;
        Debug.Log($"[Progression Choice Smoke] {(passed ? "PASS" : "FAIL")}; level={experience.Level}; " +
                  $"Q/E/R={skills[0]}/{skills[1]}/{skills[2]}; choices={processedChoices}; " +
                  $"pausedAtEveryChoice={pausedAtEveryChoice}; queueCleared={queueCleared}; " +
                  "XP was synthetic, not kill-earned.");
    }

    [MenuItem("Tools/Brotato/Run Balancing Test Selected Mage QER Cast Smoke (Play Mode)")]
    private static void RunSelectedMageQerCastSmoke()
    {
        if (!EditorApplication.isPlaying || SceneManager.GetActiveScene().name != "BalancingTest")
        {
            Debug.LogError("Lệnh này chỉ dùng trong BalancingTest Play Mode.");
            return;
        }

        CharacterProgressionTest progression = Object.FindFirstObjectByType<CharacterProgressionTest>();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        FieldInfo pathField = typeof(CharacterProgressionTest).GetField("chosenPath", flags);
        FieldInfo skillsField = typeof(CharacterProgressionTest).GetField("skills", flags);
        FieldInfo mageField = typeof(CharacterProgressionTest).GetField("mage", flags);
        FieldInfo ultimateField = typeof(CharacterProgressionTest).GetField("mageUltimate", flags);
        MethodInfo castMethod = typeof(CharacterProgressionTest).GetMethod("TryCast", flags);
        if (progression == null || pathField?.GetValue(progression)?.ToString() != "Mage" ||
            skillsField?.GetValue(progression) is not int[] skills || skills.Length < 3 ||
            skills[0] < 0 || skills[1] < 0 || skills[2] < 0 || castMethod == null ||
            mageField?.GetValue(progression) is not MageCombat mage ||
            ultimateField?.GetValue(progression) is not MageUltimate ultimate)
        {
            Debug.LogError("[Mage QER Cast Smoke] BLOCKED: cần Mage đạt Level 40, có Q/E/R đã chọn và queue đã đóng.");
            return;
        }

        MethodInfo remainingMethod = typeof(MageCombat).GetMethod("IntegratedStarterRemaining", flags);
        if (remainingMethod == null)
        {
            Debug.LogError("[Mage QER Cast Smoke] BLOCKED: không đọc được cooldown starter tích hợp.");
            return;
        }

        float qBefore = (float)remainingMethod.Invoke(mage, new object[] { skills[0] });
        mageSkillSmokeQ = (bool)castMethod.Invoke(progression, new object[] { 0 });
        mageSkillSmokeQCooldown = (float)remainingMethod.Invoke(mage, new object[] { skills[0] }) - qBefore;
        float eBefore = (float)remainingMethod.Invoke(mage, new object[] { skills[1] });
        mageSkillSmokeE = (bool)castMethod.Invoke(progression, new object[] { 1 });
        mageSkillSmokeECooldown = (float)remainingMethod.Invoke(mage, new object[] { skills[1] }) - eBefore;
        mageSkillSmokeR = (bool)castMethod.Invoke(progression, new object[] { 2 });
        mageSkillSmokeProgression = progression;
        mageSkillSmokeUltimate = ultimate;
        mageSkillSmokeDeadline = EditorApplication.timeSinceStartup + 0.5d;
        mageSkillSmokePending = true;
        EditorApplication.update -= TickSelectedMageQerCastSmoke;
        EditorApplication.update += TickSelectedMageQerCastSmoke;
    }

    private static bool ReadMageUltimateOrbCharging(MageUltimate ultimate)
    {
        PropertyInfo property = typeof(MageUltimate).GetProperty("IsChargingOrb", BindingFlags.Instance | BindingFlags.NonPublic);
        return ultimate != null && property?.GetValue(ultimate) is bool charging && charging;
    }

    private static void TickSelectedMageQerCastSmoke()
    {
        if (!mageSkillSmokePending || EditorApplication.timeSinceStartup < mageSkillSmokeDeadline) return;
        mageSkillSmokePending = false;
        EditorApplication.update -= TickSelectedMageQerCastSmoke;
        bool orbCharging = ReadMageUltimateOrbCharging(mageSkillSmokeUltimate);
        bool ultimateCooldownStarted = mageSkillSmokeUltimate != null &&
            (mageSkillSmokeUltimate.Remaining > 0f || orbCharging);
        bool passed = EditorApplication.isPlaying && mageSkillSmokeProgression != null &&
            mageSkillSmokeQ && mageSkillSmokeE && mageSkillSmokeR &&
            mageSkillSmokeQCooldown > 0f && mageSkillSmokeECooldown > 0f && ultimateCooldownStarted;
        Debug.Log($"[Mage QER Cast Smoke] {(passed ? "PASS" : "FAIL")}; " +
                  $"Q={mageSkillSmokeQ}; QCooldown={mageSkillSmokeQCooldown:0.00}; " +
                  $"E={mageSkillSmokeE}; ECooldown={mageSkillSmokeECooldown:0.00}; " +
                  $"R={mageSkillSmokeR}; RRemaining={mageSkillSmokeUltimate?.Remaining:0.00}; " +
                  $"orbCharging={orbCharging}; " +
                  "invoked existing integrated TryCast path in Play Mode; synthetic XP/choices are not kill-earned.");
        mageSkillSmokeProgression = null;
        mageSkillSmokeUltimate = null;
    }

    [MenuItem("Tools/Brotato/Run Balancing Test Mage XP Bonus Smoke (Play Mode)")]
    private static void RunMageXpBonusSmoke()
    {
        if (!EditorApplication.isPlaying || SceneManager.GetActiveScene().name != "BalancingTest")
        {
            Debug.LogError("Lệnh này chỉ dùng trong BalancingTest Play Mode.");
            return;
        }

        CharacterProgressionTest progression = Object.FindFirstObjectByType<CharacterProgressionTest>();
        MageExperience experience = progression != null ? progression.GetComponent<MageExperience>() : null;
        if (progression == null || experience == null)
        {
            Debug.LogError("Không tìm thấy CharacterProgressionTest/MageExperience dùng chung trong BalancingTest.");
            return;
        }

        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        FieldInfo choosingField = typeof(CharacterProgressionTest).GetField("choosing", flags);
        FieldInfo levelField = typeof(CharacterProgressionTest).GetField("activeChoiceLevel", flags);
        FieldInfo stageField = typeof(CharacterProgressionTest).GetField("stage", flags);
        FieldInfo cardsField = typeof(CharacterProgressionTest).GetField("cards", flags);
        MethodInfo chooseMethod = typeof(CharacterProgressionTest).GetMethod("Choose", flags);
        FieldInfo pathField = typeof(CharacterProgressionTest).GetField("chosenPath", flags);
        if (choosingField == null || levelField == null || stageField == null || cardsField == null ||
            chooseMethod == null || pathField == null)
        {
            Debug.LogError("Mage XP smoke không tìm thấy API progression hiện có.");
            return;
        }

        int awards = 0;
        while (experience.Level < 4 && awards < 1000 && !(bool)choosingField.GetValue(progression))
        {
            experience.AddExperience(1);
            awards++;
        }

        IList classCards = cardsField.GetValue(progression) as IList;
        if (experience.Level != 4 || !(bool)choosingField.GetValue(progression) ||
            (int)levelField.GetValue(progression) != 4 || stageField.GetValue(progression).ToString() != "Branch" ||
            classCards == null)
        {
            Debug.LogError("[Mage XP Bonus Smoke] FAIL: Level 4 class choice did not open.");
            return;
        }

        object mageCard = null;
        foreach (object card in classCards)
        {
            int choice = (int)card.GetType().GetField("Choice", flags).GetValue(card);
            if (choice == 2) { mageCard = card; break; }
        }
        if (mageCard == null)
        {
            Debug.LogError("[Mage XP Bonus Smoke] FAIL: Mage class card missing.");
            return;
        }
        chooseMethod.Invoke(progression, new[] { mageCard });

        IList branchCards = cardsField.GetValue(progression) as IList;
        if (branchCards == null || branchCards.Count == 0 || stageField.GetValue(progression).ToString() != "Branch")
        {
            Debug.LogError("[Mage XP Bonus Smoke] FAIL: Mage element choice did not open.");
            return;
        }
        string branchName = (string)branchCards[0].GetType().GetField("Name", flags).GetValue(branchCards[0]);
        chooseMethod.Invoke(progression, new[] { branchCards[0] });

        float actual = experience.ExperienceMultiplier;
        System.Type rulesType = typeof(CharacterProgressionTest).Assembly.GetType("GameplayProgressionRules");
        FieldInfo bonusField = rulesType?.GetField("MageBonusXpAtSelection", BindingFlags.Static | BindingFlags.NonPublic);
        float expected = bonusField != null ? 1f + (float)bonusField.GetRawConstantValue() : float.NaN;
        bool passed = actual == expected && pathField.GetValue(progression).ToString() == "Mage" &&
                      !(bool)choosingField.GetValue(progression) && Time.timeScale > 0f;
        Debug.Log($"[Mage XP Bonus Smoke] {(passed ? "PASS" : "FAIL")}; level={experience.Level}; " +
                  $"mageMultiplier={actual:0.###}; expected={expected:0.###}; " +
                  $"branch={branchName}; XP was synthetic, not kill-earned.");
    }

    [MenuItem("Tools/Brotato/Run Balancing Test Mage Kill XP Smoke (Play Mode)")]
    private static void RunMageKillXpSmoke()
    {
        if (!EditorApplication.isPlaying || SceneManager.GetActiveScene().name != "BalancingTest")
        {
            Debug.LogError("Lệnh này chỉ dùng trong BalancingTest Play Mode.");
            return;
        }

        CharacterProgressionTest progression = Object.FindFirstObjectByType<CharacterProgressionTest>();
        MageExperience experience = progression != null ? progression.GetComponent<MageExperience>() : null;
        EnemySpawner enemySpawner = Object.FindFirstObjectByType<EnemySpawner>();
        if (progression == null || experience == null || enemySpawner == null)
        {
            Debug.LogError("Mage kill XP smoke thiếu progression hoặc EnemySpawner.");
            return;
        }

        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        FieldInfo choosingField = typeof(CharacterProgressionTest).GetField("choosing", flags);
        FieldInfo activeChoiceLevelField = typeof(CharacterProgressionTest).GetField("activeChoiceLevel", flags);
        FieldInfo stageField = typeof(CharacterProgressionTest).GetField("stage", flags);
        FieldInfo cardsField = typeof(CharacterProgressionTest).GetField("cards", flags);
        FieldInfo pathField = typeof(CharacterProgressionTest).GetField("chosenPath", flags);
        FieldInfo mageHealthField = typeof(CharacterProgressionTest).GetField("mageHealth", flags);
        FieldInfo liveTargetsField = typeof(CharacterProgressionTest).GetField("liveTargets", flags);
        MethodInfo chooseMethod = typeof(CharacterProgressionTest).GetMethod("Choose", flags);
        MethodInfo bindEnemiesMethod = typeof(CharacterProgressionTest).GetMethod("BindLiveEnemies", flags);
        MethodInfo ownedEnemiesMethod = typeof(EnemySpawner).GetMethod("GetOwnedEnemies", BindingFlags.Instance | BindingFlags.Public);
        if (choosingField == null || activeChoiceLevelField == null || stageField == null || cardsField == null ||
            pathField == null || mageHealthField == null || liveTargetsField == null || chooseMethod == null ||
            bindEnemiesMethod == null || ownedEnemiesMethod == null)
        {
            Debug.LogError("Mage kill XP smoke không tìm thấy API progression/roster hiện có.");
            return;
        }

        int xpAwards = 0;
        while (experience.Level < 4 && xpAwards < 1000 && !(bool)choosingField.GetValue(progression))
        {
            experience.AddExperience(1);
            xpAwards++;
        }
        IList cards = cardsField.GetValue(progression) as IList;
        if (experience.Level != 4 || !(bool)choosingField.GetValue(progression) ||
            (int)activeChoiceLevelField.GetValue(progression) != 4 || cards == null)
        {
            Debug.LogError("[Mage Kill XP Smoke] FAIL: Level 4 class choice did not open.");
            return;
        }

        object mageCard = null;
        foreach (object card in cards)
            if ((int)card.GetType().GetField("Choice", flags).GetValue(card) == 2) { mageCard = card; break; }
        if (mageCard == null)
        {
            Debug.LogError("[Mage Kill XP Smoke] FAIL: Mage class card missing.");
            return;
        }
        chooseMethod.Invoke(progression, new[] { mageCard });
        cards = cardsField.GetValue(progression) as IList;
        if (cards == null || cards.Count == 0 || !(bool)choosingField.GetValue(progression))
        {
            Debug.LogError("[Mage Kill XP Smoke] FAIL: Mage branch choice did not open.");
            return;
        }
        string branchName = (string)cards[0].GetType().GetField("Name", flags).GetValue(cards[0]);
        chooseMethod.Invoke(progression, new[] { cards[0] });

        bindEnemiesMethod.Invoke(progression, new object[] { true });
        EnemyHealth[] spawned = ownedEnemiesMethod.Invoke(enemySpawner, null) as EnemyHealth[];
        EnemyHealth target = null;
        if (spawned != null)
            foreach (EnemyHealth candidate in spawned)
                if (candidate != null && candidate.CurrentHealth > 0 && candidate.gameObject.activeInHierarchy)
                {
                    target = candidate;
                    break;
                }
        if (target == null)
        {
            Debug.LogError("[Mage Kill XP Smoke] FAIL: no living owned spawn to defeat.");
            return;
        }

        PlayerHealth mageHealth = mageHealthField.GetValue(progression) as PlayerHealth;
        if (mageHealth == null)
        {
            Debug.LogError("[Mage Kill XP Smoke] FAIL: selected Mage has no live PlayerHealth.");
            return;
        }
        mageHealth.SetDamageEnabled(false);

        long totalBefore = experience.CurrentExperience;
        for (int level = 1; level < experience.Level; level++)
            totalBefore += experience.RequiredExperienceForLevel(level);
        int baseReward = target.ExperienceReward >= 0
            ? target.ExperienceReward
            : Mathf.CeilToInt(target.MaxHealth * ReadXpPerEnemyHp());
        int expectedAward = Mathf.Max(1, Mathf.RoundToInt(baseReward * experience.ExperienceMultiplier));
        int enemyMaxHp = target.MaxHealth;
        target.TakeDamage(target.CurrentHealth);

        long totalAfter = experience.CurrentExperience;
        for (int level = 1; level < experience.Level; level++)
            totalAfter += experience.RequiredExperienceForLevel(level);
        long actualAward = totalAfter - totalBefore;
        bool activeRoster = System.Array.IndexOf(liveTargetsField.GetValue(progression) as EnemyHealth[], target) >= 0;
        bool passed = activeRoster && target.CurrentHealth <= 0 && experience.ExperienceMultiplier > 1f &&
                      actualAward == expectedAward;
        Debug.Log($"[Mage Kill XP Smoke] {(passed ? "PASS" : "FAIL")}; baseReward={baseReward}; " +
                  $"multiplier={experience.ExperienceMultiplier:0.###}; expectedAward={expectedAward}; " +
                  $"actualAward={actualAward}; enemyMaxHp={enemyMaxHp}; activeRoster={activeRoster}; " +
                  $"branch={branchName}; XP to reach Mage choice was synthetic.");
    }

    private static float ReadXpPerEnemyHp()
    {
        System.Type rulesType = typeof(CharacterProgressionTest).Assembly.GetType("GameplayProgressionRules");
        FieldInfo xpPerHp = rulesType?.GetField("XpPerEnemyHp", BindingFlags.Static | BindingFlags.NonPublic);
        return xpPerHp != null ? (float)xpPerHp.GetRawConstantValue() : 0f;
    }

    [MenuItem("Tools/Brotato/Run Balancing Test Melee Lifesteal Smoke (Play Mode)")]
    private static void RunMeleeLifestealSmoke()
    {
        if (!EditorApplication.isPlaying || SceneManager.GetActiveScene().name != "BalancingTest")
        {
            Debug.LogError("Lệnh này chỉ dùng trong BalancingTest Play Mode.");
            return;
        }

        CharacterProgressionTest progression = Object.FindFirstObjectByType<CharacterProgressionTest>();
        MageExperience experience = progression != null ? progression.GetComponent<MageExperience>() : null;
        EnemySpawner enemySpawner = Object.FindFirstObjectByType<EnemySpawner>();
        if (progression == null || experience == null || enemySpawner == null)
        {
            Debug.LogError("Melee lifesteal smoke thiếu progression hoặc EnemySpawner.");
            return;
        }

        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        FieldInfo choosingField = typeof(CharacterProgressionTest).GetField("choosing", flags);
        FieldInfo activeChoiceLevelField = typeof(CharacterProgressionTest).GetField("activeChoiceLevel", flags);
        FieldInfo cardsField = typeof(CharacterProgressionTest).GetField("cards", flags);
        FieldInfo meleeField = typeof(CharacterProgressionTest).GetField("melee", flags);
        FieldInfo liveTargetsField = typeof(CharacterProgressionTest).GetField("liveTargets", flags);
        MethodInfo chooseMethod = typeof(CharacterProgressionTest).GetMethod("Choose", flags);
        MethodInfo bindEnemiesMethod = typeof(CharacterProgressionTest).GetMethod("BindLiveEnemies", flags);
        MethodInfo ownedEnemiesMethod = typeof(EnemySpawner).GetMethod("GetOwnedEnemies", BindingFlags.Instance | BindingFlags.Public);
        if (choosingField == null || activeChoiceLevelField == null || cardsField == null || meleeField == null ||
            liveTargetsField == null || chooseMethod == null || bindEnemiesMethod == null || ownedEnemiesMethod == null)
        {
            Debug.LogError("Melee lifesteal smoke không tìm thấy API progression/roster hiện có.");
            return;
        }

        int awards = 0;
        while (experience.Level < 4 && awards < 1000 && !(bool)choosingField.GetValue(progression))
        {
            experience.AddExperience(1);
            awards++;
        }
        IList cards = cardsField.GetValue(progression) as IList;
        if (experience.Level != 4 || !(bool)choosingField.GetValue(progression) || cards == null)
        {
            Debug.LogError("[Melee Lifesteal Smoke] FAIL: Level 4 class choice did not open.");
            return;
        }

        object meleeCard = null;
        foreach (object card in cards)
            if ((int)card.GetType().GetField("Choice", flags).GetValue(card) == 1) { meleeCard = card; break; }
        if (meleeCard == null)
        {
            Debug.LogError("[Melee Lifesteal Smoke] FAIL: Melee class card missing.");
            return;
        }
        chooseMethod.Invoke(progression, new[] { meleeCard });
        cards = cardsField.GetValue(progression) as IList;
        if (cards == null || cards.Count == 0 || !(bool)choosingField.GetValue(progression) ||
            (int)activeChoiceLevelField.GetValue(progression) != 4)
        {
            Debug.LogError("[Melee Lifesteal Smoke] FAIL: Melee branch choice did not open.");
            return;
        }
        string branchName = (string)cards[0].GetType().GetField("Name", flags).GetValue(cards[0]);
        chooseMethod.Invoke(progression, new[] { cards[0] });

        MeleeController melee = meleeField.GetValue(progression) as MeleeController;
        FieldInfo healthField = typeof(MeleeController).GetField("integratedPlayerHealth", flags);
        PlayerHealth playerHealth = healthField?.GetValue(melee) as PlayerHealth;
        if (melee == null || playerHealth == null || playerHealth.CurrentHealth <= 0)
        {
            Debug.LogError("[Melee Lifesteal Smoke] FAIL: Melee live PlayerHealth not bound.");
            return;
        }
        playerHealth.SetDamageEnabled(false);
        FieldInfo currentHealthField = typeof(PlayerHealth).GetField("currentHealth", flags);
        currentHealthField?.SetValue(playerHealth, playerHealth.MaxHealth - 40);

        bindEnemiesMethod.Invoke(progression, new object[] { true });
        EnemyHealth[] spawned = ownedEnemiesMethod.Invoke(enemySpawner, null) as EnemyHealth[];
        EnemyHealth target = null;
        if (spawned != null)
            foreach (EnemyHealth candidate in spawned)
                if (candidate != null && candidate.CurrentHealth > 0 && candidate.gameObject.activeInHierarchy)
                {
                    target = candidate;
                    break;
                }
        if (target == null)
        {
            Debug.LogError("[Melee Lifesteal Smoke] FAIL: no living owned spawn to hit.");
            return;
        }

        System.Type targetType = typeof(MeleeController).GetNestedType("PreviewTarget", BindingFlags.NonPublic);
        object previewTarget = targetType != null ? System.Activator.CreateInstance(targetType, true) : null;
        FieldInfo liveEnemyField = targetType?.GetField("LiveEnemy", BindingFlags.Instance | BindingFlags.Public);
        FieldInfo rendererField = targetType?.GetField("Renderer", BindingFlags.Instance | BindingFlags.Public);
        MethodInfo damageMethod = typeof(MeleeController).GetMethod("ApplyTrainingDamage", flags);
        PropertyInfo lifeStealProperty = typeof(CharacterProgressionTest).GetProperty("LifeSteal", flags);
        if (previewTarget == null || liveEnemyField == null || rendererField == null || damageMethod == null ||
            lifeStealProperty == null || currentHealthField == null)
        {
            Debug.LogError("[Melee Lifesteal Smoke] FAIL: live melee damage test seam unavailable.");
            return;
        }
        liveEnemyField.SetValue(previewTarget, target);
        rendererField.SetValue(previewTarget, target.GetComponentInChildren<SpriteRenderer>());

        float lifeSteal = (float)lifeStealProperty.GetValue(progression);
        int playerHpBefore = playerHealth.CurrentHealth;
        int enemyHpBefore = target.CurrentHealth;
        damageMethod.Invoke(melee, new object[] { previewTarget, 20f, 0 });
        int actualDamage = enemyHpBefore - target.CurrentHealth;
        int healExpected = Mathf.FloorToInt(actualDamage * lifeSteal);
        int healed = playerHealth.CurrentHealth - playerHpBefore;
        bool activeRoster = System.Array.IndexOf(liveTargetsField.GetValue(progression) as EnemyHealth[], target) >= 0;
        bool passed = activeRoster && actualDamage > 0 && lifeSteal > 0f && healed == healExpected && healed > 0;
        Debug.Log($"[Melee Lifesteal Smoke] {(passed ? "PASS" : "FAIL")}; branch={branchName}; " +
                  $"lifeSteal={lifeSteal:0.###}; damage={actualDamage}; expectedHeal={healExpected}; " +
                  $"actualHeal={healed}; enemyHp={enemyHpBefore}->{target.CurrentHealth}; " +
                  $"playerHp={playerHpBefore}->{playerHealth.CurrentHealth}; activeRoster={activeRoster}; " +
                  "damage method invoked by Editor harness; no input/animation timing asserted.");
    }

    [MenuItem("Tools/Brotato/Run Balancing Test Selected Mage Map Persistence Smoke (Play Mode)")]
    private static void RunSelectedMageMapPersistenceSmoke()
    {
        if (!EditorApplication.isPlaying || SceneManager.GetActiveScene().name != "BalancingTest")
        {
            Debug.LogError("Lệnh này chỉ dùng trong BalancingTest Play Mode.");
            return;
        }

        CharacterProgressionTest progression = Object.FindFirstObjectByType<CharacterProgressionTest>();
        MageExperience experience = progression != null ? progression.GetComponent<MageExperience>() : null;
        MapManager mapManager = Object.FindFirstObjectByType<MapManager>();
        WaveManager waveManager = Object.FindFirstObjectByType<WaveManager>();
        if (progression == null || experience == null || mapManager == null || waveManager == null)
        {
            Debug.LogError("Selected Mage map persistence smoke thiếu progression/map/wave.");
            return;
        }

        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        FieldInfo mageField = typeof(CharacterProgressionTest).GetField("mage", flags);
        FieldInfo choosingField = typeof(CharacterProgressionTest).GetField("choosing", flags);
        FieldInfo cardsField = typeof(CharacterProgressionTest).GetField("cards", flags);
        FieldInfo choiceLevelField = typeof(CharacterProgressionTest).GetField("activeChoiceLevel", flags);
        FieldInfo stageField = typeof(CharacterProgressionTest).GetField("stage", flags);
        FieldInfo pathField = typeof(CharacterProgressionTest).GetField("chosenPath", flags);
        FieldInfo branchField = typeof(CharacterProgressionTest).GetField("selectedBranch", flags);
        FieldInfo statLevelsField = typeof(CharacterProgressionTest).GetField("statLevels", flags);
        FieldInfo branchStatLevelsField = typeof(CharacterProgressionTest).GetField("branchStatLevels", flags);
        FieldInfo skillsField = typeof(CharacterProgressionTest).GetField("skills", flags);
        FieldInfo passiveRanksField = typeof(CharacterProgressionTest).GetField("passiveRanks", flags);
        MethodInfo chooseMethod = typeof(CharacterProgressionTest).GetMethod("Choose", flags);
        MethodInfo waveUpdateMethod = typeof(WaveManager).GetMethod("Update", flags);
        if (mageField == null || choosingField == null || cardsField == null || chooseMethod == null ||
            choiceLevelField == null || stageField == null || pathField == null || branchField == null ||
            statLevelsField == null || branchStatLevelsField == null || skillsField == null ||
            passiveRanksField == null || waveUpdateMethod == null || Keyboard.current == null)
        {
            Debug.LogError("[Map Progression Persistence Smoke] FAIL: progression choices unavailable.");
            return;
        }

        int awards = 0;
        while (experience.Level < 4 && awards < 1000 && !(bool)choosingField.GetValue(progression))
        {
            experience.AddExperience(1);
            awards++;
        }
        IList cards = cardsField.GetValue(progression) as IList;
        if (experience.Level != 4 || !(bool)choosingField.GetValue(progression) || cards == null)
        {
            Debug.LogError("[Map Progression Persistence Smoke] FAIL: Level 4 choice did not open.");
            return;
        }
        object mageCard = null;
        foreach (object card in cards)
            if ((int)card.GetType().GetField("Choice", flags).GetValue(card) == 2) { mageCard = card; break; }
        if (mageCard == null)
        {
            Debug.LogError("[Map Progression Persistence Smoke] FAIL: Mage class card missing.");
            return;
        }
        chooseMethod.Invoke(progression, new[] { mageCard });
        cards = cardsField.GetValue(progression) as IList;
        if (cards == null || cards.Count == 0 || !(bool)choosingField.GetValue(progression))
        {
            Debug.LogError("[Map Progression Persistence Smoke] FAIL: Mage branch choice did not open.");
            return;
        }
        chooseMethod.Invoke(progression, new[] { cards[0] });

        MageCombat mage = mageField.GetValue(progression) as MageCombat;
        if (mage == null || !mage.gameObject.activeInHierarchy)
        {
            Debug.LogError("[Map Progression Persistence Smoke] FAIL: selected Mage actor did not activate.");
            return;
        }

        while (experience.Level < 40) experience.AddExperience(1);
        bool sawQ = false, sawE = false, sawR = false;
        int choicesProcessed = 0;
        while ((bool)choosingField.GetValue(progression) && choicesProcessed < 128)
        {
            int choiceLevel = (int)choiceLevelField.GetValue(progression);
            string stage = stageField.GetValue(progression).ToString();
            if (choiceLevel == 15 && stage == "FirstCore") sawQ = true;
            if (choiceLevel == 28 && stage == "SecondCore") sawE = true;
            if (choiceLevel == 40 && stage == "Ultimate") sawR = true;

            IList choices = cardsField.GetValue(progression) as IList;
            if (choices == null || choices.Count == 0)
            {
                Debug.LogError($"[Map Progression Persistence Smoke] FAIL: Level {choiceLevel} has no choices.");
                return;
            }
            chooseMethod.Invoke(progression, new[] { choices[0] });
            choicesProcessed++;
        }

        int[] skillsBefore = skillsField.GetValue(progression) as int[];
        int[] passivesBefore = passiveRanksField.GetValue(progression) as int[];
        if (experience.Level != 40 || (bool)choosingField.GetValue(progression) ||
            Time.timeScale <= 0f || !sawQ || !sawE || !sawR || skillsBefore == null ||
            skillsBefore.Length < 3 || skillsBefore[0] < 0 || skillsBefore[1] < 0 || skillsBefore[2] < 0 ||
            passivesBefore == null)
        {
            Debug.LogError("[Map Progression Persistence Smoke] FAIL: Q/E/R or Level 40 choice queue did not finish.");
            return;
        }

        int levelBefore = experience.Level;
        int currentXpBefore = experience.CurrentExperience;
        float multiplierBefore = experience.ExperienceMultiplier;
        string pathBefore = pathField.GetValue(progression).ToString();
        int branchBefore = (int)branchField.GetValue(progression);
        int statLevelsBefore = (int)statLevelsField.GetValue(progression);
        int branchStatLevelsBefore = (int)branchStatLevelsField.GetValue(progression);
        int[] skillSnapshot = (int[])skillsBefore.Clone();
        int[] passiveSnapshot = (int[])passivesBefore.Clone();
        Vector3 oldPosition = mage.transform.position;
        InputSettings.UpdateMode previousMode = InputSystem.settings.updateMode;
        try
        {
            InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
            for (int i = 0; i < 3; i++)
            {
                InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(Key.N));
                InputSystem.Update();
                waveUpdateMethod.Invoke(waveManager, null);
                InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
                InputSystem.Update();
            }
        }
        finally
        {
            InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
            InputSystem.Update();
            InputSystem.settings.updateMode = previousMode;
        }

        MapSettings nextMap = mapManager.CurrentSettings;
        bool mapAdvanced = mapManager.CurrentMap == 1 && nextMap != null;
        bool actorMoved = mapAdvanced && Mathf.Abs(mage.transform.position.x - nextMap.centerX) < .01f;
        int[] skillsAfter = skillsField.GetValue(progression) as int[];
        int[] passivesAfter = passiveRanksField.GetValue(progression) as int[];
        bool choicesPreserved = pathField.GetValue(progression).ToString() == pathBefore &&
                                (int)branchField.GetValue(progression) == branchBefore &&
                                (int)statLevelsField.GetValue(progression) == statLevelsBefore &&
                                (int)branchStatLevelsField.GetValue(progression) == branchStatLevelsBefore &&
                                SameValues(skillSnapshot, skillsAfter) && SameValues(passiveSnapshot, passivesAfter);
        bool progressionPreserved = experience.Level == levelBefore &&
                                    experience.CurrentExperience == currentXpBefore &&
                                    Mathf.Approximately(experience.ExperienceMultiplier, multiplierBefore) &&
                                    choicesPreserved;
        bool onMoonFarm = mapAdvanced && nextMap.biomeName == "Moon" && !waveManager.IsBossPhase;
        bool passed = actorMoved && progressionPreserved && onMoonFarm && choicesProcessed > 0;
        Debug.Log($"[Map Progression Persistence Smoke] {(passed ? "PASS" : "FAIL")}; " +
                  $"map={mapManager.CurrentMap}:{nextMap?.biomeName}; phase={waveManager.CurrentPhase + 1}; " +
                  $"actorX={oldPosition.x:0.##}->{mage.transform.position.x:0.##}; " +
                  $"mapCenterX={nextMap?.centerX:0.##}; actorMoved={actorMoved}; " +
                  $"levelXp={levelBefore}/{currentXpBefore}->{experience.Level}/{experience.CurrentExperience}; " +
                  $"mageMultiplier={multiplierBefore:0.##}; path={pathBefore}; branch={branchBefore}; " +
                  $"QER={skillSnapshot[0]}/{skillSnapshot[1]}/{skillSnapshot[2]}; choices={choicesProcessed}; " +
                  $"statLevels={statLevelsBefore}; branchStatLevels={branchStatLevelsBefore}; " +
                  $"passives={string.Join("/", passiveSnapshot)}; choicesPreserved={choicesPreserved}; " +
                  $"progressionPreserved={progressionPreserved}; synthetic XP/N events; WaveManager.Update transitions.");
    }

    private static bool SameValues(int[] expected, int[] actual)
    {
        if (expected == null || actual == null || expected.Length != actual.Length) return false;
        for (int i = 0; i < expected.Length; i++)
            if (expected[i] != actual[i]) return false;
        return true;
    }

    [MenuItem("Tools/Brotato/Run Balancing Test Selected Melee Map Persistence Smoke (Play Mode)")]
    private static void RunSelectedMeleeMapPersistenceSmoke()
    {
        if (!EditorApplication.isPlaying || SceneManager.GetActiveScene().name != "BalancingTest")
        {
            Debug.LogError("Lệnh này chỉ dùng trong BalancingTest Play Mode.");
            return;
        }

        CharacterProgressionTest progression = Object.FindFirstObjectByType<CharacterProgressionTest>();
        MageExperience experience = progression != null ? progression.GetComponent<MageExperience>() : null;
        MapManager mapManager = Object.FindFirstObjectByType<MapManager>();
        WaveManager waveManager = Object.FindFirstObjectByType<WaveManager>();
        if (progression == null || experience == null || mapManager == null || waveManager == null)
        {
            Debug.LogError("Selected Melee map persistence smoke thiếu progression/map/wave.");
            return;
        }

        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        FieldInfo meleeField = typeof(CharacterProgressionTest).GetField("melee", flags);
        FieldInfo choosingField = typeof(CharacterProgressionTest).GetField("choosing", flags);
        FieldInfo cardsField = typeof(CharacterProgressionTest).GetField("cards", flags);
        MethodInfo chooseMethod = typeof(CharacterProgressionTest).GetMethod("Choose", flags);
        MethodInfo advancePhaseMethod = typeof(WaveManager).GetMethod("AdvanceMapPhase", flags);
        if (meleeField == null || choosingField == null || cardsField == null || chooseMethod == null || advancePhaseMethod == null)
        {
            Debug.LogError("[Melee Map Persistence Smoke] FAIL: progression choices unavailable.");
            return;
        }

        int awards = 0;
        while (experience.Level < 4 && awards < 1000 && !(bool)choosingField.GetValue(progression))
        {
            experience.AddExperience(1);
            awards++;
        }
        IList cards = cardsField.GetValue(progression) as IList;
        if (experience.Level != 4 || !(bool)choosingField.GetValue(progression) || cards == null)
        {
            Debug.LogError("[Melee Map Persistence Smoke] FAIL: Level 4 class choice did not open.");
            return;
        }
        object meleeCard = null;
        foreach (object card in cards)
            if ((int)card.GetType().GetField("Choice", flags).GetValue(card) == 1) { meleeCard = card; break; }
        if (meleeCard == null)
        {
            Debug.LogError("[Melee Map Persistence Smoke] FAIL: Melee class card missing.");
            return;
        }
        chooseMethod.Invoke(progression, new[] { meleeCard });
        cards = cardsField.GetValue(progression) as IList;
        if (cards == null || cards.Count == 0 || !(bool)choosingField.GetValue(progression))
        {
            Debug.LogError("[Melee Map Persistence Smoke] FAIL: Melee branch choice did not open.");
            return;
        }
        chooseMethod.Invoke(progression, new[] { cards[0] });

        MeleeController melee = meleeField.GetValue(progression) as MeleeController;
        if (melee == null || !melee.gameObject.activeInHierarchy)
        {
            Debug.LogError("[Melee Map Persistence Smoke] FAIL: selected Melee actor did not activate.");
            return;
        }
        PropertyInfo actorProperty = typeof(MeleeController).GetProperty("IntegratedPlayerTransform", flags);
        Transform actor = actorProperty?.GetValue(melee) as Transform;
        if (actor == null)
        {
            Debug.LogError("[Melee Map Persistence Smoke] FAIL: integrated Melee actor property unavailable.");
            return;
        }

        int levelBefore = experience.Level;
        int currentXpBefore = experience.CurrentExperience;
        float multiplierBefore = experience.ExperienceMultiplier;
        Vector3 oldPosition = actor.position;
        for (int i = 0; i < 3; i++) advancePhaseMethod.Invoke(waveManager, null);

        MapSettings nextMap = mapManager.CurrentSettings;
        bool mapAdvanced = mapManager.CurrentMap == 1 && nextMap != null;
        bool actorMoved = mapAdvanced && Mathf.Abs(actor.position.x - nextMap.centerX) < .01f;
        bool progressionPreserved = experience.Level == levelBefore &&
                                    experience.CurrentExperience == currentXpBefore &&
                                    Mathf.Approximately(experience.ExperienceMultiplier, multiplierBefore);
        bool onMoonFarm = mapAdvanced && nextMap.biomeName == "Moon" && !waveManager.IsBossPhase;
        bool passed = actorMoved && progressionPreserved && onMoonFarm;
        Debug.Log($"[Melee Map Persistence Smoke] {(passed ? "PASS" : "FAIL")}; " +
                  $"map={mapManager.CurrentMap}:{nextMap?.biomeName}; phase={waveManager.CurrentPhase + 1}; " +
                  $"actorX={oldPosition.x:0.##}->{actor.position.x:0.##}; mapCenterX={nextMap?.centerX:0.##}; " +
                  $"actorMoved={actorMoved}; levelXp={levelBefore}/{currentXpBefore}->{experience.Level}/{experience.CurrentExperience}; " +
                  $"xpMultiplier={multiplierBefore:0.##}; progressionPreserved={progressionPreserved}; " +
                  "level-4 setup XP was synthetic; phases advanced through the existing WaveManager method.");
    }

    [MenuItem("Tools/Brotato/Run Balancing Test Selected Class Restart Smoke (Play Mode)")]
    private static void RunSelectedClassRestartSmoke()
    {
        if (!EditorApplication.isPlaying || SceneManager.GetActiveScene().name != "BalancingTest")
        {
            Debug.LogError("Lệnh này chỉ dùng trong BalancingTest Play Mode.");
            return;
        }

        CharacterProgressionTest progression = Object.FindFirstObjectByType<CharacterProgressionTest>();
        MageExperience experience = progression != null ? progression.GetComponent<MageExperience>() : null;
        GameManager game = Object.FindFirstObjectByType<GameManager>();
        if (progression == null || experience == null || game == null)
        {
            Debug.LogError("Selected class restart smoke thiếu progression/GameManager.");
            return;
        }

        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        FieldInfo choosingField = typeof(CharacterProgressionTest).GetField("choosing", flags);
        FieldInfo cardsField = typeof(CharacterProgressionTest).GetField("cards", flags);
        FieldInfo chosenPathField = typeof(CharacterProgressionTest).GetField("chosenPath", flags);
        MethodInfo chooseMethod = typeof(CharacterProgressionTest).GetMethod("Choose", flags);
        if (choosingField == null || cardsField == null || chosenPathField == null || chooseMethod == null)
        {
            Debug.LogError("[Selected Class Restart Smoke] FAIL: progression choice API unavailable.");
            return;
        }

        int awards = 0;
        while (experience.Level < 4 && awards < 1000 && !(bool)choosingField.GetValue(progression))
        {
            experience.AddExperience(1);
            awards++;
        }
        IList cards = cardsField.GetValue(progression) as IList;
        if (experience.Level != 4 || !(bool)choosingField.GetValue(progression) || cards == null)
        {
            Debug.LogError("[Selected Class Restart Smoke] FAIL: Level 4 class choice did not open.");
            return;
        }

        object meleeCard = null;
        foreach (object card in cards)
            if ((int)card.GetType().GetField("Choice", flags).GetValue(card) == 1) { meleeCard = card; break; }
        if (meleeCard == null)
        {
            Debug.LogError("[Selected Class Restart Smoke] FAIL: Melee class card missing.");
            return;
        }
        chooseMethod.Invoke(progression, new[] { meleeCard });
        cards = cardsField.GetValue(progression) as IList;
        if (cards == null || cards.Count == 0 || !(bool)choosingField.GetValue(progression))
        {
            Debug.LogError("[Selected Class Restart Smoke] FAIL: Melee branch choice did not open.");
            return;
        }
        chooseMethod.Invoke(progression, new[] { cards[0] });
        bool classWasSelected = chosenPathField.GetValue(progression)?.ToString() == "Melee";
        if (!classWasSelected)
        {
            Debug.LogError("[Selected Class Restart Smoke] FAIL: Melee selection was not retained before restart.");
            return;
        }

        selectedRestartSmokePending = true;
        selectedRestartDeadline = 0;
        SceneManager.sceneLoaded -= OnSelectedClassRestartSceneLoaded;
        SceneManager.sceneLoaded += OnSelectedClassRestartSceneLoaded;
        EditorApplication.update -= TickSelectedClassRestartSmoke;
        EditorApplication.update += TickSelectedClassRestartSmoke;
        MethodInfo restart = typeof(GameManager).GetMethod("RestartRound", flags);
        if (restart == null)
        {
            selectedRestartSmokePending = false;
            EditorApplication.update -= TickSelectedClassRestartSmoke;
            SceneManager.sceneLoaded -= OnSelectedClassRestartSceneLoaded;
            Debug.LogError("[Selected Class Restart Smoke] FAIL: restart method unavailable.");
            return;
        }
        restart.Invoke(game, null);
    }

    private static void OnSelectedClassRestartSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!selectedRestartSmokePending || scene.name != "BalancingTest") return;
        selectedRestartDeadline = EditorApplication.timeSinceStartup + 10;
    }

    private static void TickSelectedClassRestartSmoke()
    {
        if (!selectedRestartSmokePending || selectedRestartDeadline <= 0) return;

        CharacterProgressionTest progression = Object.FindFirstObjectByType<CharacterProgressionTest>();
        MageExperience experience = progression != null ? progression.GetComponent<MageExperience>() : null;
        GameManager game = Object.FindFirstObjectByType<GameManager>();
        WaveManager wave = Object.FindFirstObjectByType<WaveManager>();
        MapManager map = Object.FindFirstObjectByType<MapManager>();
        EnemySpawner spawner = Object.FindFirstObjectByType<EnemySpawner>();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        FieldInfo chosenPathField = typeof(CharacterProgressionTest).GetField("chosenPath", flags);

        bool singleProgression = Object.FindObjectsByType<CharacterProgressionTest>(FindObjectsSortMode.None).Length == 1 &&
                                 Object.FindObjectsByType<MageExperience>(FindObjectsSortMode.None).Length == 1;
        bool classReset = progression != null && chosenPathField?.GetValue(progression) == null;
        bool progressionReset = experience != null && experience.Level == 1 &&
                                experience.CurrentExperience == 0 && ReadTotalExperience(experience) == 0 &&
                                Mathf.Approximately(experience.ExperienceMultiplier, 1f);
        bool runReset = game != null && game.IsPlaying && wave != null && wave.CurrentPhase == 0 &&
                        map != null && map.CurrentMap == 0 && Time.timeScale == 1f;

        long totalBefore = ReadTotalExperience(experience);
        EnemyHealth target = null;
        if (spawner != null)
            foreach (EnemyHealth enemy in spawner.GetOwnedEnemies())
                if (enemy != null && enemy.CurrentHealth > 0 && enemy.gameObject.activeInHierarchy)
                { target = enemy; break; }

        if (target == null && EditorApplication.timeSinceStartup < selectedRestartDeadline) return;

        int expectedReward = target == null ? 0 : target.ExperienceReward >= 0
            ? target.ExperienceReward : Mathf.CeilToInt(target.MaxHealth * ReadXpPerEnemyHp());
        if (target != null) target.TakeDamage(target.CurrentHealth);
        long actualReward = ReadTotalExperience(experience) - totalBefore;
        bool oneReward = target != null && target.CurrentHealth <= 0 && expectedReward > 0 &&
                         actualReward == expectedReward;
        bool passed = singleProgression && classReset && progressionReset && runReset && oneReward;
        selectedRestartSmokePending = false;
        EditorApplication.update -= TickSelectedClassRestartSmoke;
        SceneManager.sceneLoaded -= OnSelectedClassRestartSceneLoaded;
        Debug.Log($"[Selected Class Restart Smoke] {(passed ? "PASS" : "FAIL")}; " +
                  $"progressionInstances={Object.FindObjectsByType<CharacterProgressionTest>(FindObjectsSortMode.None).Length}; " +
                  $"experienceInstances={Object.FindObjectsByType<MageExperience>(FindObjectsSortMode.None).Length}; " +
                  $"classReset={classReset}; levelXp={experience?.Level}/{experience?.CurrentExperience}; " +
                  $"runReset={runReset}; enemyReward={expectedReward}; actualReward={actualReward}; " +
                  $"singleReward={oneReward}; setup XP to select Melee was synthetic; restart/kill used existing runtime paths.");
    }

    private static long ReadTotalExperience(MageExperience experience)
    {
        if (experience == null) return -1;
        long total = experience.CurrentExperience;
        for (int level = 1; level < experience.Level; level++)
            total += experience.RequiredExperienceForLevel(level);
        return total;
    }

    private static void AdvanceProgression(int targetLevel)
    {
        if (!EditorApplication.isPlaying || SceneManager.GetActiveScene().name != "BalancingTest")
        {
            Debug.LogError("Lệnh này chỉ dùng trong BalancingTest Play Mode.");
            return;
        }

        MageExperience experience = Object.FindFirstObjectByType<MageExperience>();
        if (experience == null)
        {
            Debug.LogError("Không tìm thấy MageExperience dùng chung trong BalancingTest.");
            return;
        }

        int awards = 0;
        while (experience.Level < targetLevel && awards < 10000)
        {
            experience.AddExperience(1);
            awards++;
        }
        Debug.Log($"[BalancingTest Editor Hook] Progression advanced to requested level {targetLevel}; " +
                  $"current level {experience.Level}, " +
                  $"{awards} synthetic +1 EXP awards; this is not kill-earned EXP.");
    }

    [MenuItem("Tools/Brotato/Disable Balancing Test Player Damage (Play Mode)")]
    private static void DisableTestPlayerDamage() => SetTestPlayerDamage(false);

    [MenuItem("Tools/Brotato/Enable Balancing Test Player Damage (Play Mode)")]
    private static void EnableTestPlayerDamage() => SetTestPlayerDamage(true);

    private static void SetTestPlayerDamage(bool enabled)
    {
        if (!EditorApplication.isPlaying || SceneManager.GetActiveScene().name != "BalancingTest")
        {
            Debug.LogError("Lệnh này chỉ dùng trong BalancingTest Play Mode.");
            return;
        }

        PlayerHealth health = Object.FindFirstObjectByType<PlayerHealth>();
        if (health == null)
        {
            Debug.LogError("Không tìm thấy PlayerHealth đang hoạt động trong BalancingTest.");
            return;
        }

        health.SetDamageEnabled(enabled);
        Debug.Log($"[BalancingTest Editor Hook] Player damage enabled={enabled}; runtime only.");
    }

    [MenuItem("Tools/Brotato/Setup Balancing Test Live Character Progression")]
    private static void Setup()
    {
        Scene test = SceneManager.GetSceneByPath(TestPath);
        if (!test.IsValid() || !test.isLoaded)
        {
            Debug.LogError("Mở Assets/Scenes/BalancingTest.unity trước khi thiết lập.");
            return;
        }
        if (FindRoot<CharacterProgressionTest>(test) != null)
        {
            Debug.LogError("BalancingTest đã có CharacterProgressionTest; dừng để tránh tạo trùng.");
            return;
        }

        EnemySpawner spawner = FindRoot<EnemySpawner>(test);
        GameManager game = FindRoot<GameManager>(test);
        PlayerHealth originalPlayer = FindRoot<PlayerHealth>(test);
        if (spawner == null || game == null || originalPlayer == null)
        {
            Debug.LogError("BalancingTest thiếu EnemySpawner, GameManager hoặc PlayerHealth gốc.");
            return;
        }

        Scene reference = EditorSceneManager.OpenScene(ReferencePath, OpenSceneMode.Additive);
        CharacterProgressionTest sourceManager = FindRoot<CharacterProgressionTest>(reference);
        if (sourceManager == null)
        {
            EditorSceneManager.CloseScene(reference, true);
            Debug.LogError("Không tìm thấy CharacterProgressionTest trong scene tham chiếu.");
            return;
        }

        SerializedObject sourceData = new SerializedObject(sourceManager);
        GameObject sourceGun = sourceData.FindProperty("gunRoot").objectReferenceValue as GameObject;
        GameObject sourceMelee = sourceData.FindProperty("meleeRoot").objectReferenceValue as GameObject;
        GameObject sourceMage = sourceData.FindProperty("mageRoot").objectReferenceValue as GameObject;
        if (sourceGun == null || sourceMelee == null || sourceMage == null)
        {
            EditorSceneManager.CloseScene(reference, true);
            Debug.LogError("Scene tham chiếu thiếu root Gun, Melee hoặc Mage.");
            return;
        }

        GameObject gunRoot = CopyRoot(sourceGun, test);
        GameObject meleeRoot = CopyRoot(sourceMelee, test);
        GameObject mageRoot = CopyRoot(sourceMage, test);
        GameObject managerRoot = CopyRoot(sourceManager.gameObject, test);
        CharacterProgressionTest manager = managerRoot.GetComponent<CharacterProgressionTest>();
        SerializedObject managerData = new SerializedObject(manager);
        managerData.FindProperty("gunRoot").objectReferenceValue = gunRoot;
        managerData.FindProperty("meleeRoot").objectReferenceValue = meleeRoot;
        managerData.FindProperty("mageRoot").objectReferenceValue = mageRoot;
        managerData.FindProperty("liveRunMode").boolValue = true;
        managerData.FindProperty("liveEnemySpawner").objectReferenceValue = spawner;
        managerData.FindProperty("liveGameManager").objectReferenceValue = game;
        managerData.ApplyModifiedPropertiesWithoutUndo();

        SetIntegrated(gunRoot.GetComponentInChildren<GunSkillTestArena>(true));
        SetIntegrated(meleeRoot.GetComponentInChildren<MeleeController>(true));
        SetIntegrated(mageRoot.GetComponentInChildren<MageCombat>(true));
        gunRoot.SetActive(false);
        meleeRoot.SetActive(false);
        mageRoot.SetActive(false);
        managerRoot.transform.SetSiblingIndex(0);

        foreach (GameObject root in test.GetRootGameObjects())
        {
            if (root == managerRoot || root == gunRoot || root == meleeRoot || root == mageRoot) continue;
            if (root.name == "Player" || root.name == "Main Camera") root.SetActive(false);
        }
        BalancingRunExperience oldProgression = originalPlayer.GetComponent<BalancingRunExperience>();
        if (oldProgression != null) Undo.DestroyObjectImmediate(oldProgression);

        EditorSceneManager.CloseScene(reference, true);
        EditorSceneManager.MarkSceneDirty(test);
        EditorSceneManager.SaveScene(test);
        Debug.Log("BalancingTest đã nhận các root chọn hệ hiện có; CharacterProgressionTest dùng quái của EnemySpawner làm nguồn EXP, scene chính không đổi.");
    }

    private static void SetIntegrated(Object component)
    {
        if (component == null) return;
        var serialized = new SerializedObject(component);
        SerializedProperty integrated = serialized.FindProperty("integrated");
        if (integrated == null) return; // MageCombat receives Integrated before its inactive root is activated.
        integrated.boolValue = true;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static GameObject CopyRoot(GameObject source, Scene destination)
    {
        GameObject copy = Object.Instantiate(source);
        copy.name = source.name;
        SceneManager.MoveGameObjectToScene(copy, destination);
        return copy;
    }

    private static T FindRoot<T>(Scene scene) where T : Component
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            T component = root.GetComponent<T>();
            if (component != null) return component;
        }
        return null;
    }
}
#endif
