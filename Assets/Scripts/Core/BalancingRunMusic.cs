using UnityEngine;

[RequireComponent(typeof(AudioSource))]
internal sealed class BalancingRunMusic : MonoBehaviour
{
    private const string Preferences = "Brotato.MainMenu.";
    private const string Root = "BalancingTestMusic/";
    private static readonly string[] MapTracks = { "Forest", "Moon", "Inferno", "Tundra" };
    private static readonly string[] BossTracks = { "", "140-1", "140-2", "140-3" };

    private AudioSource source;
    private GameManager game;
    private const string ClearTrack = "141-1";

    internal void Initialize(GameManager manager, int mapIndex)
    {
        game = manager;
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = Mathf.Clamp01(PlayerPrefs.GetFloat(Preferences + "Volume", .58f));
        source.mute = PlayerPrefs.GetInt(Preferences + "Music", 1) == 0;
        PlayMap(mapIndex);
    }

    internal void PlayMap(int index) => Play(MapTracks[Mathf.Clamp(index, 0, MapTracks.Length - 1)], true);

    internal void PlayBoss(int index)
    {
        if (index > 0 && index < BossTracks.Length) Play(BossTracks[index], true);
    }

    internal void PlayClear()
    {
        if (source.isPlaying && source.clip != null && source.clip.name == ClearTrack) return;
        Play(ClearTrack, false);
    }

    private void Play(string track, bool loop)
    {
        AudioClip clip = Resources.Load<AudioClip>(Root + track);
        if (clip == null) Debug.LogWarning($"Missing music track: {Root}{track}.", this);
        source.Stop();
        source.clip = clip;
        source.loop = loop;
        if (clip != null) source.Play();
    }

    private void Update()
    {
        if (game == null || game.State != GameManager.GameState.GameOver) return;
        if (source.isPlaying) source.Stop();
    }
}
