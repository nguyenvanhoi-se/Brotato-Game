using System.Collections.Generic;
using UnityEngine;

// Cue numbers are the stable IDs in the AudioPreview catalog.
internal sealed class GameplayAudio : MonoBehaviour
{
    internal enum Phase { Launch, Hit, Windup, Travel, End }
    private static GameplayAudio active;
    private readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
    private readonly Dictionary<(int, Phase), float> lastPlayed = new Dictionary<(int, Phase), float>();
    private AudioSource effects;
    private readonly List<AudioSource> loops = new List<AudioSource>();
    private bool loopsPaused;

    internal static void StartLoop(Component emitter, GameObject effect, int cue)
    {
        if (!EnabledFor(emitter) || !active.clips.TryGetValue($"{cue}_Loop", out AudioClip clip)) return;
        var source = effect.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.clip = clip;
        source.loop = true;
        source.spatialBlend = 0f;
        source.volume = .18f;
        source.Play();
        if (Time.timeScale == 0f) source.Pause();
        active.loops.Add(source);
    }

    private void LateUpdate()
    {
        bool pause = Time.timeScale == 0f;
        for (int i = loops.Count - 1; i >= 0; i--)
        {
            AudioSource source = loops[i];
            if (source == null) loops.RemoveAt(i);
            else if (pause != loopsPaused)
            {
                if (pause) source.Pause();
                else source.UnPause();
            }
        }
        loopsPaused = pause;
    }

    internal static bool EnabledFor(Component emitter) =>
        active != null && emitter.gameObject.scene == active.gameObject.scene;

    private void Awake()
    {
        active = this;
        foreach (AudioClip clip in Resources.LoadAll<AudioClip>("GameplayAudio"))
            clips.Add(clip.name, clip);
        foreach (AudioClip clip in Resources.LoadAll<AudioClip>("GameplayAudioRevision"))
            clips[clip.name] = clip;
        effects = gameObject.AddComponent<AudioSource>();
        effects.playOnAwake = false;
        effects.spatialBlend = 0f;
        effects.volume = .68f;
        // Keep one listener when the selected character's camera changes.
        foreach (AudioListener listener in FindObjectsByType<AudioListener>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (listener.gameObject.scene == gameObject.scene) listener.enabled = false;
        if (!TryGetComponent<AudioListener>(out var ownListener))
            ownListener = gameObject.AddComponent<AudioListener>();
        ownListener.enabled = true;
    }

    internal static void Play(Component emitter, int cue, Phase phase = Phase.Launch, float volume = 1f)
    {
        if (!EnabledFor(emitter)) return;
        var key = (cue, phase);
        float now = Time.unscaledTime;
        if (active.lastPlayed.TryGetValue(key, out float previous) && now - previous < .06f) return;
        if (!active.clips.TryGetValue($"{cue}_{phase}", out AudioClip clip)) return;
        active.lastPlayed[key] = now;
        active.effects.PlayOneShot(clip, volume);
    }

    private void OnDestroy()
    {
        if (active == this) active = null;
    }
}
