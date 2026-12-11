using System.Collections;
using UnityEngine;

namespace MiniGames.KnifeHit
{
    /// <summary>Presentation-only feedback. It observes gameplay results and never participates in collision.</summary>
    public sealed class KnifeHitFeedback : MonoBehaviour
    {
        [SerializeField] private KnifeHitController controller;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private Transform feedbackRoot;
        [SerializeField] private AudioClip throwClip;
        [SerializeField] private AudioClip embedClip;
        [SerializeField] private AudioClip clashClip;
        [SerializeField] private AudioClip victoryClip;
        [SerializeField] private AudioClip defeatClip;
        [SerializeField] private Material particleMaterial;

        private Coroutine resultAnimation;

        public KnifeHitController Controller => controller;
        public AudioSource Source => audioSource;
        public Transform FeedbackRoot => feedbackRoot;
        public Material ParticleMaterial => particleMaterial;
        public bool IsConfigured => controller != null && audioSource != null && feedbackRoot != null &&
                                    particleMaterial != null;
        public bool HasCompleteAudioSet => throwClip != null && embedClip != null && clashClip != null &&
                                           victoryClip != null && defeatClip != null;

        private void Awake()
        {
            if (controller == null) controller = GetComponent<KnifeHitController>();
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
        }

        private void OnEnable()
        {
            if (controller == null) return;
            controller.ThrowStarted += OnThrowStarted;
            controller.ThrowResolved += OnThrowResolved;
            controller.RunCompleted += OnRunCompleted;
        }

        private void OnDisable()
        {
            if (controller != null)
            {
                controller.ThrowStarted -= OnThrowStarted;
                controller.ThrowResolved -= OnThrowResolved;
                controller.RunCompleted -= OnRunCompleted;
            }
            if (resultAnimation != null) StopCoroutine(resultAnimation);
            resultAnimation = null;
            ClearEffects();
        }

        private void OnThrowStarted(Vector3 position)
        {
            Play(throwClip);
            Burst(position, new Color(0.96f, 0.92f, 0.72f), 3, 0.45f, 0.08f, 0.09f);
        }

        private void OnThrowResolved(KnifeHitThrowResult result)
        {
            Vector3 position = controller.Target != null
                ? controller.Target.transform.TransformPoint(result.TargetLocalContactPoint)
                : transform.position;
            if (result.Outcome == KnifeHitOutcome.SuccessfulHit)
            {
                Play(embedClip);
                Burst(position, new Color(0.72f, 0.43f, 0.22f), 6, 0.5f, 0.11f, 0.14f);
            }
            else
            {
                Play(clashClip);
                Burst(position, new Color(0.9f, 0.48f, 0.2f), 7, 0.65f, 0.12f, 0.16f);
            }
        }

        private void OnRunCompleted(KnifeHitRunResult result)
        {
            bool won = result.Outcome == KnifeHitRunOutcome.Victory;
            Play(won ? victoryClip : defeatClip);
            Transform panel = won ? controller.VictoryPanel.transform : controller.DefeatPanel.transform;
            panel.localScale = Vector3.one * 0.82f;
            if (resultAnimation != null) StopCoroutine(resultAnimation);
            resultAnimation = StartCoroutine(AnimateResult(panel));

            if (won && controller.Target != null)
                Burst(controller.Target.transform.position, new Color(0.82f, 0.58f, 0.3f), 14, 0.85f, 0.16f, 0.24f);
        }

        private IEnumerator AnimateResult(Transform panel)
        {
            const float duration = 0.24f;
            float elapsed = 0f;
            while (elapsed < duration && panel != null)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = 1f - Mathf.Pow(1f - t, 3f);
                panel.localScale = Vector3.one * Mathf.Lerp(0.82f, 1f, eased);
                yield return null;
            }
            if (panel != null) panel.localScale = Vector3.one;
            resultAnimation = null;
        }

        private void Play(AudioClip clip)
        {
            if (clip != null && audioSource != null) audioSource.PlayOneShot(clip);
        }

        private void Burst(Vector3 position, Color color, int count, float speed, float size, float lifetime)
        {
            GameObject effect = new GameObject("KnifeHitBurst");
            effect.SetActive(false);
            if (feedbackRoot != null) effect.transform.SetParent(feedbackRoot, true);
            effect.transform.position = position;
            ParticleSystem particles = effect.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = particles.main;
            main.duration = lifetime;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime * 0.55f, lifetime);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.55f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.55f, size);
            main.startColor = color;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = 0.12f;
            ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = particles.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f,
                new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0.15f)));
            ParticleSystem.ColorOverLifetimeModule colorOverLifetime = particles.colorOverLifetime;
            colorOverLifetime.enabled = true;
            var alphaFade = new Gradient();
            alphaFade.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0.95f, 0f), new GradientAlphaKey(0f, 1f) });
            colorOverLifetime.color = new ParticleSystem.MinMaxGradient(alphaFade);
            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });
            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.12f;
            ParticleSystemRenderer renderer = effect.GetComponent<ParticleSystemRenderer>();
            if (particleMaterial == null)
            {
                Debug.LogError("KnifeHitFeedback thiếu material cho particle burst.", this);
                Destroy(effect);
                return;
            }
            renderer.sharedMaterial = particleMaterial;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sortingLayerName = "Default";
            renderer.sortingOrder = 12;
            effect.SetActive(true);
            particles.Play();
            Destroy(effect, lifetime + 0.2f);
        }

        private void ClearEffects()
        {
            if (feedbackRoot == null) return;
            for (int i = feedbackRoot.childCount - 1; i >= 0; i--)
                Destroy(feedbackRoot.GetChild(i).gameObject);
        }
    }
}
