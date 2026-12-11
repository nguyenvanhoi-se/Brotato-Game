using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Một map trong scene. Bốn biome đã dựng sẵn nằm cạnh nhau trên trục X,
/// cách nhau 35 đơn vị: Forest 0, Moon 35, Inferno 70, Tundra 105.
/// </summary>
[Serializable]
public class MapSettings
{
    public string biomeName = "Forest";
    public float centerX = 0f;
    [Tooltip("Quái được phép ra ở map này. Màu quái nên khớp màu biome.")]
    public EnemySpawnEntry[] enemies;
    [Tooltip("Các pha farm nối tiếp trong một lượt map thử nghiệm.")]
    public MapSpawnPhase[] phases;
    public bool useEnemyMix;
    [Min(0)] public int eliteBudget;
    public MapBossPhase bossPhase;
}

[Serializable]
public class MapSpawnPhase
{
    public string phaseName = "Farm";
    [Min(1f)] public float duration = 40f;
    public GameObject enemyPrefab;
    [Min(1)] public int enemyHealth = 15;
    [Min(1)] public int enemyDamage = 10;
    [Min(0.1f)] public float enemySpeed = 2f;
    [Min(0.05f)] public float spawnInterval = 2f;
    [Min(1)] public int spawnBatch = 1;
    [Min(1)] public int maxEnemiesAlive = 5;
    [Min(-1)] public int experienceReward = -1;
}

[Serializable]
public class MapBossPhase
{
    public GameObject bossPrefab;
    [Min(1f)] public float targetDuration = 45f;
    public GameObject supportPrefab;
    [Min(1)] public int supportHealth = 15;
    [Min(1)] public int supportDamage = 10;
    [Min(0.1f)] public float supportSpeed = 2f;
    [Min(0.05f)] public float supportSpawnInterval = 6f;
    [Min(0)] public int supportMaxAlive = 3;
    [Min(-1)] public int supportExperienceReward = -1;
}

/// <summary>
/// Quản lý 4 map nằm chung một scene. Chuyển map = dời Player sang vùng kế,
/// xoá quái cũ, đổi bảng màu quái, hồi đầy máu.
/// </summary>
public class MapManager : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private EnemySpawner enemySpawner;
    private Camera playerCamera;
    [SerializeField] private MapSettings[] maps;

    [Header("Kích thước vùng chơi")]
    [Tooltip("Nửa bề rộng map, tính bằng unit. Map 30 ô thì 15.")]
    [SerializeField, Min(1f)] private float mapHalfWidth = 14f;
    [SerializeField, Min(1f)] private float mapHalfHeight = 8f;

    [Header("Nhạc nền")]
    [SerializeField, Range(0f, 1f)] private float musicBedVolume = .36f;

    private const string MusicPreferences = "Brotato.MainMenu.";
    private const float MusicFadeSeconds = .45f;
    private AudioSource musicSource;
    private Coroutine musicTransition;
    private string requestedBiome;

    public int CurrentMap { get; private set; } = 0;
    public event Action<Vector3> PlayerRelocated;
    public int TotalMaps => maps != null ? maps.Length : 0;
    public bool IsLastMap => CurrentMap >= TotalMaps - 1;
    public MapSettings CurrentSettings =>
        maps != null && maps.Length > 0 ? maps[Mathf.Clamp(CurrentMap, 0, maps.Length - 1)] : null;

    public MapSettings SettingsAt(int index) =>
        maps != null && index >= 0 && index < maps.Length ? maps[index] : null;

    public void BindPlayerActor(Transform actor, PlayerHealth health, Camera camera = null)
    {
        if (actor == null) return;
        player = actor;
        playerHealth = health;
        playerCamera = camera;
        playerController = actor.GetComponent<PlayerController>();
        ApplyCurrentMap();
    }

    // Đưa bảng màu quái + biên map của map hiện tại vào.
    public void ApplyCurrentMap()
    {
        if (CurrentSettings == null)
        {
            return;
        }

        if (enemySpawner != null)
        {
            enemySpawner.SetEnemyTypes(CurrentSettings.enemies);
            if (CurrentSettings.useEnemyMix)
                enemySpawner.ConfigureLiveMap(PlayableArea);
        }

        if (playerController != null)
        {
            playerController.SetMapBounds(CurrentSettings.centerX, mapHalfWidth, mapHalfHeight);
        }

        if (!CurrentSettings.useEnemyMix)
        {
            PlayMapMusic(CurrentSettings.biomeName);
            return;
        }
        Rect area = PlayableArea;
        if (player != null) BalancingMapBoundary.Bind(player.gameObject, area);
        if (playerCamera != null) BalancingMapBoundary.Bind(playerCamera.gameObject, area);
    }

    private void PlayMapMusic(string biome)
    {
        if (requestedBiome == biome) return;
        requestedBiome = biome;
        AudioClip clip = Resources.Load<AudioClip>($"BiomeMusic/{biome}");
        if (musicSource == null)
        {
            if (clip == null) return;
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.spatialBlend = 0f;
            musicSource.loop = true;
            musicSource.volume = 0f;
            musicSource.mute = PlayerPrefs.GetInt(MusicPreferences + "Music", 1) == 0;
        }
        ChangeMusic(clip);
    }

    internal void StopMusic()
    {
        if (musicSource == null) return;
        requestedBiome = null;
        ChangeMusic(null);
    }

    private void ChangeMusic(AudioClip clip)
    {
        if (musicTransition != null) StopCoroutine(musicTransition);
        musicTransition = StartCoroutine(TransitionMusic(clip));
    }

    private IEnumerator TransitionMusic(AudioClip clip)
    {
        if (musicSource.isPlaying) yield return FadeMusic(0f);
        musicSource.Stop();
        musicSource.clip = clip;
        if (clip != null)
        {
            musicSource.Play();
            float setting = Mathf.Clamp01(PlayerPrefs.GetFloat(MusicPreferences + "Volume", .58f));
            yield return FadeMusic(musicBedVolume * setting);
        }
        musicTransition = null;
    }

    private IEnumerator FadeMusic(float target)
    {
        float start = musicSource.volume;
        for (float elapsed = 0f; elapsed < MusicFadeSeconds; elapsed += Time.unscaledDeltaTime)
        {
            musicSource.volume = Mathf.Lerp(start, target, elapsed / MusicFadeSeconds);
            yield return null;
        }
        musicSource.volume = target;
    }

    internal Rect PlayableArea => new Rect(CurrentSettings.centerX - mapHalfWidth, -mapHalfHeight,
        mapHalfWidth * 2f, mapHalfHeight * 2f);

    // Sang map kế: đổi bảng quái, dời Player về giữa vùng mới, hồi đầy máu.
    public void AdvanceToNextMap()
    {
        if (IsLastMap)
        {
            return;
        }

        MoveToMap(CurrentMap + 1);
    }

    internal void MoveToMap(int index)
    {
        if (SettingsAt(index) == null) return;
        CurrentMap = index;
        ApplyCurrentMap();

        if (enemySpawner != null)
        {
            enemySpawner.ClearEnemies();
        }

        if (player != null)
        {
            player.position = new Vector3(CurrentSettings.centerX, 0f, player.position.z);
            PlayerRelocated?.Invoke(player.position);
        }

        if (playerHealth != null)
        {
            playerHealth.RestoreFullHealth();
        }

        Debug.Log($"[Map] Sang map {CurrentMap + 1}/{TotalMaps}: {CurrentSettings.biomeName} " +
                  $"(tâm X = {CurrentSettings.centerX}).");
    }
}
