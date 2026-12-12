using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Playing,
        WaveComplete,
        GameOver,
        Victory,
        MapClear
    }

    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private WaveManager waveManager;

    public GameState State { get; private set; } = GameState.Playing;
    public bool IsPlaying => State == GameState.Playing && !MinigameOpen;
    internal bool MinigameOpen { get; private set; }

    internal bool PauseForMinigame()
    {
        if (!IsPlaying || Time.timeScale <= 0f)
            return false;
        MinigameOpen = true;
        Time.timeScale = 0f;
        return true;
    }

    internal void ResumeAfterMinigame(float previousScale)
    {
        if (!MinigameOpen)
            return;
        MinigameOpen = false;
        Time.timeScale = previousScale;
    }
    internal bool UseProgressionHud { get; set; }
    internal string RunStatusText => waveManager != null
        ? $"Map {waveManager.CurrentMapNumber}/{waveManager.TotalMaps} · {waveManager.StageLabel} · {Mathf.CeilToInt(waveManager.RemainingTime)}s"
        : "";
    private PlayerController movement;
    private bool movementWasEnabled;
    private WeaponAim[] weapons;
    private bool[] weaponsWereEnabled;
    private ConceptBRunResult runResult;

    public void BindPlayerHealth(PlayerHealth selectedPlayerHealth)
    {
        if (selectedPlayerHealth == null || playerHealth == selectedPlayerHealth) return;
        if (playerHealth != null) playerHealth.Died -= GameOver;
        playerHealth = selectedPlayerHealth;
        if (isActiveAndEnabled) playerHealth.Died += GameOver;
    }

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.Died += GameOver;
        }
    }

    private void Start()
    {
        if (playerHealth == null || enemySpawner == null || waveManager == null)
        {
            Debug.LogError("GameManager: hãy gắn Player Health, Enemy Spawner và Wave Manager trong Inspector.", this);
        }
    }

    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.Died -= GameOver;
        }
    }

    private void OnDestroy()
    {
        if (runResult != null) runResult.Close();
        Time.timeScale = 1f;
    }

    public void CompleteWave()
    {
        if (!IsPlaying || waveManager == null) return;
        // Nếu Player đã chết thì không chuyển kết quả sang Wave Complete.
        if (playerHealth != null && playerHealth.CurrentHealth <= 0)
        {
            GameOver();
            return;
        }

        if (waveManager.IsLastWave && waveManager.IsLastMap)
        {
            EndRound(GameState.Victory);
            return;
        }

        EndRound(GameState.WaveComplete);
        waveManager.BeginIntermission();
    }

    // Gọi khi hết wave cuối của map cuối nhưng chưa kết thúc trận.
    public void CompleteLastMap()
    {
        if (!IsPlaying && State != GameState.WaveComplete) return;
        State = GameState.Playing;
        EndRound(GameState.Victory);
    }

    internal bool ShowMapClear()
    {
        if (!IsPlaying || Time.timeScale <= 0f) return false;
        State = GameState.MapClear;
        waveManager?.SaveNextMapCheckpoint();
        Time.timeScale = 0f;
        if (waveManager != null)
            runResult = ConceptBRunResult.Show(gameObject.scene, State, waveManager, waveManager.ContinueAfterMapClear, ReturnToLobby);
        return true;
    }

    internal bool ResumeFromMapClear()
    {
        if (State != GameState.MapClear) return false;
        if (runResult != null) runResult.Close();
        runResult = null;
        State = GameState.Playing;
        Time.timeScale = 1f;
        return true;
    }

    public void BeginNextWave()
    {
        if (State != GameState.WaveComplete) return;
        State = GameState.Playing;
        if (movement != null) movement.enabled = movementWasEnabled;
        if (weapons != null)
            for (int i = 0; i < weapons.Length; i++)
                if (weapons[i] != null) weapons[i].enabled = weaponsWereEnabled[i];
        if (playerHealth != null) playerHealth.SetDamageEnabled(true);
        if (enemySpawner != null) enemySpawner.enabled = true;
        Time.timeScale = 1f;
    }

    private void GameOver()
    {
        EndRound(GameState.GameOver);
    }

    private void EndRound(GameState result)
    {
        if (!IsPlaying)
        {
            return;
        }

        State = result;
        if (result is GameState.GameOver or GameState.Victory)
        {
            waveManager?.FinishSavedRun(result == GameState.Victory);
            waveManager?.StopMapMusic();
        }

        if (enemySpawner != null)
        {
            enemySpawner.enabled = false;
            enemySpawner.ClearEnemies();
        }

        foreach (Bullet bullet in FindObjectsByType<Bullet>(FindObjectsSortMode.None))
        {
            if (bullet.gameObject.scene != gameObject.scene) continue;
            bullet.gameObject.SetActive(false);
            Destroy(bullet.gameObject);
        }

        if (playerHealth != null)
        {
            playerHealth.SetDamageEnabled(false);
            movement = playerHealth.GetComponent<PlayerController>();
            if (movement != null)
            {
                movementWasEnabled = movement.enabled;
                movement.enabled = false;
            }

            weapons = playerHealth.GetComponentsInChildren<WeaponAim>();
            weaponsWereEnabled = new bool[weapons.Length];
            for (int i = 0; i < weapons.Length; i++)
            {
                weaponsWereEnabled[i] = weapons[i].enabled;
                weapons[i].enabled = false;
            }
        }

        // Dừng physics, đạn, quái và các bộ đếm dùng thời gian gameplay.
        Time.timeScale = 0f;
        if (waveManager?.UsesMapClearScreen == true)
        {
            if (result == GameState.GameOver)
                runResult = ConceptBRunResult.Show(gameObject.scene, result, waveManager, RestartRound, ReturnToLobby);
            else if (result == GameState.Victory)
                runResult = ConceptBRunResult.Show(gameObject.scene, result, waveManager, ReturnToLobby, null);
        }
        Debug.Log(result == GameState.GameOver ? "GAME OVER" : $"WAVE {waveManager.CurrentWave} COMPLETE");
    }

    private void RestartRound()
    {
        string scenePath = gameObject.scene.path;
        if (!Application.CanStreamedLevelBeLoaded(scenePath))
        {
#if UNITY_EDITOR
            // BalancingTest is deliberately not in the build profile. Keep the
            // restart button usable in its isolated Editor Play Mode trial.
            Time.timeScale = 1f;
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(
                scenePath, new LoadSceneParameters(LoadSceneMode.Single));
            return;
#else
            Debug.LogError("Hãy thêm GameScene vào Scene List của Build Profiles để dùng nút chơi lại.", this);
            return;
#endif
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(scenePath);
    }

    private static void ReturnToLobby()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Assets/Scenes/MainMenu.unity");
    }

    private void OnGUI()
    {
        if (MinigameOpen || runResult != null) return;
        if (playerHealth == null || waveManager == null)
        {
            return;
        }

        // UI tối giản cho prototype; sẽ thay bằng Canvas khi hoàn thiện UI.
        if (!UseProgressionHud)
        {
            GUI.Box(new Rect(15f, 15f, 210f, 100f),
                $"Map {waveManager.CurrentMapNumber}/{waveManager.TotalMaps}\n" +
                $"{waveManager.StageLabel}\n" +
                $"HP: {playerHealth.CurrentHealth}/{playerHealth.MaxHealth}\n" +
                $"Time: {Mathf.CeilToInt(waveManager.RemainingTime)}s");
        }

        if (IsPlaying)
        {
            return;
        }

        float x = (Screen.width - 300f) / 2f;
        float y = (Screen.height - 140f) / 2f;
        if (State == GameState.WaveComplete)
        {
            string next = waveManager.IsLastWave && !waveManager.IsLastMap
                ? $"Next map in {Mathf.CeilToInt(waveManager.IntermissionRemaining)}s"
                : $"Next wave in {Mathf.CeilToInt(waveManager.IntermissionRemaining)}s";
            GUI.Box(new Rect(x, y, 300f, 100f),
                $"WAVE {waveManager.CurrentWave} COMPLETE\n{next}");
            return;
        }

        string title = State == GameState.GameOver ? "GAME OVER" : "ALL MAPS CLEARED";
        string detail = State == GameState.GameOver
            ? $"Map {waveManager.CurrentMapNumber} · Wave {waveManager.CurrentWave}"
            : $"Cleared {waveManager.TotalMaps} maps";

        GUI.Box(new Rect(x, y, 300f, 140f), $"{title}\n{detail}");
        if (GUI.Button(new Rect(x + 60f, y + 80f, 180f, 35f), "PLAY AGAIN"))
        {
            RestartRound();
        }
    }
}
