using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class BalancingTestSceneSetup
{
    private const string ScenePath = "Assets/Scenes/BalancingTest.unity";

    [MenuItem("Tools/Brotato/Configure Balancing Test Maps")]
    private static void ConfigureBalancingTestMaps()
    {
        Scene scene = SceneManager.GetSceneByPath(ScenePath);
        if (!scene.IsValid() || !scene.isLoaded)
        {
            Debug.LogError("Mở Assets/Scenes/BalancingTest.unity trước khi cấu hình.");
            return;
        }

        MapManager manager = Object.FindFirstObjectByType<MapManager>();
        WaveManager wave = Object.FindFirstObjectByType<WaveManager>();
        if (manager == null || wave == null)
        {
            Debug.LogError("BalancingTest cần MapManager và WaveManager.");
            return;
        }

        string[] normalPaths =
        {
            "Assets/Prefabs/Enemy/Normal/Brown/Enemy_Normal_Brown.prefab",
            "Assets/Prefabs/Enemy/Normal/Green/Enemy_Normal_Green.prefab",
            "Assets/Prefabs/Enemy/Normal/Red/Enemy_Normal_Red.prefab",
            "Assets/Prefabs/Enemy/Normal/Snow/Enemy_Normal_Snow.prefab"
        };
        string[] bossPaths =
        {
            "",
            "Assets/Prefabs/Enemy/Boss/Skeleton/SkeletonBoss.prefab",
            "Assets/Prefabs/Enemy/Boss/LavaGolem/LavaGolemBoss.prefab",
            "Assets/Prefabs/Enemy/Boss/Yeti/YetiBoss.prefab"
        };
        float[][] intervals =
        {
            new[] { 1.8f, 1.2f, .9f }, new[] { 1.5f, 1f, .75f },
            new[] { 1.2f, .85f, .65f }, new[] { 1f, .75f, .55f }
        };
        int[][] caps =
        {
            new[] { 8, 11, 14 }, new[] { 11, 14, 17 }, new[] { 14, 17, 20 }, new[] { 17, 20, 23 }
        };
        int[] hp = { 40, 50, 60, 70 };
        int[] xp = { 13, 23, 29, 29 };
        float[] speed = { 2f, 2.1f, 2.2f, 2.3f };
        int[] eliteBudget = { 4, 5, 6, 7 };
        float[] supportInterval = { 0f, 6f, 7.5f, 7.5f };
        int[] supportCap = { 0, 3, 4, 5 };

        var mapData = new SerializedObject(manager);
        SerializedProperty maps = mapData.FindProperty("maps");
        if (maps == null || maps.arraySize != 4)
        {
            Debug.LogError("BalancingTest phải có đúng 4 MapSettings từ GameScene.");
            return;
        }

        for (int mapIndex = 0; mapIndex < 4; mapIndex++)
        {
            SerializedProperty map = maps.GetArrayElementAtIndex(mapIndex);
            map.FindPropertyRelative("eliteBudget").intValue = eliteBudget[mapIndex];
            SerializedProperty phases = map.FindPropertyRelative("phases");
            phases.arraySize = 3;
            GameObject normal = AssetDatabase.LoadAssetAtPath<GameObject>(normalPaths[mapIndex]);
            for (int phaseIndex = 0; phaseIndex < 3; phaseIndex++)
            {
                SerializedProperty phase = phases.GetArrayElementAtIndex(phaseIndex);
                phase.FindPropertyRelative("phaseName").stringValue = $"Farm {phaseIndex + 1}";
                phase.FindPropertyRelative("duration").floatValue = 40f;
                phase.FindPropertyRelative("enemyPrefab").objectReferenceValue = normal;
                phase.FindPropertyRelative("enemyHealth").intValue = hp[mapIndex];
                phase.FindPropertyRelative("enemyDamage").intValue = 10;
                phase.FindPropertyRelative("enemySpeed").floatValue = speed[mapIndex];
                phase.FindPropertyRelative("spawnInterval").floatValue = intervals[mapIndex][phaseIndex];
                phase.FindPropertyRelative("spawnBatch").intValue = 1;
                phase.FindPropertyRelative("maxEnemiesAlive").intValue = caps[mapIndex][phaseIndex];
                phase.FindPropertyRelative("experienceReward").intValue = xp[mapIndex];
            }

            SerializedProperty boss = map.FindPropertyRelative("bossPhase");
            boss.FindPropertyRelative("bossPrefab").objectReferenceValue = string.IsNullOrEmpty(bossPaths[mapIndex])
                ? null : AssetDatabase.LoadAssetAtPath<GameObject>(bossPaths[mapIndex]);
            boss.FindPropertyRelative("targetDuration").floatValue = 45f;
            boss.FindPropertyRelative("supportPrefab").objectReferenceValue = normal;
            boss.FindPropertyRelative("supportHealth").intValue = hp[mapIndex];
            boss.FindPropertyRelative("supportDamage").intValue = 10;
            boss.FindPropertyRelative("supportSpeed").floatValue = speed[mapIndex];
            boss.FindPropertyRelative("supportSpawnInterval").floatValue = supportInterval[mapIndex];
            boss.FindPropertyRelative("supportMaxAlive").intValue = supportCap[mapIndex];
            boss.FindPropertyRelative("supportExperienceReward").intValue = xp[mapIndex];
        }

        mapData.ApplyModifiedPropertiesWithoutUndo();
        var waveData = new SerializedObject(wave);
        waveData.FindProperty("useMapPhases").boolValue = true;
        waveData.ApplyModifiedPropertiesWithoutUndo();

        // The integrated BalancingTest progression owns EXP when liveRunMode is
        // enabled. Do not add a second progression component in that setup.
        CharacterProgressionTest integratedProgression = Object.FindFirstObjectByType<CharacterProgressionTest>();
        bool hasLiveProgression = integratedProgression != null &&
            new SerializedObject(integratedProgression).FindProperty("liveRunMode").boolValue;
        if (!hasLiveProgression)
        {
            PlayerHealth player = Object.FindFirstObjectByType<PlayerHealth>();
            if (player == null)
            {
                Debug.LogError("BalancingTest không có PlayerHealth để gắn progression.");
                return;
            }
            BalancingRunExperience progression = player.GetComponent<BalancingRunExperience>();
            if (progression == null) progression = Undo.AddComponent<BalancingRunExperience>(player.gameObject);
            var progressionData = new SerializedObject(progression);
            progressionData.FindProperty("enemySpawner").objectReferenceValue = Object.FindFirstObjectByType<EnemySpawner>();
            progressionData.ApplyModifiedPropertiesWithoutUndo();
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("BalancingTest: đã cấu hình 4 map × 3 pha farm và nối EXP. UI chọn nâng cấp ba hệ chưa được tích hợp vào GameScene.");
    }
}
