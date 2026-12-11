using UnityEngine;

namespace MiniGames.KnifeHit
{
    [CreateAssetMenu(menuName = "Mini Games/Knife Hit/Config", fileName = "KnifeHitConfig")]
    public sealed class KnifeHitConfig : ScriptableObject
    {
        [SerializeField, Min(1)] private int requiredKnifeCount = 8;
        [SerializeField, Min(0)] private int initialEmbeddedKnifeCount = 2;
        [SerializeField] private float rotationSpeedDegreesPerSecond = 90f;
        [SerializeField, Min(0.1f)] private float projectileSpeed = 15f;
        [SerializeField, Min(0f)] private float throwCooldown = 0.2f;
        [SerializeField, Min(0.1f)] private float targetRadius = 1.28f;
        [SerializeField, Range(0.01f, 0.5f)] private float collisionAngleThreshold = 0.12f;
        [SerializeField, Range(0f, 0.05f)] private float collisionDistancePadding = 0.01f;
        [SerializeField, Range(0.001f, 0.1f)] private float collisionSweepStepDistance = 0.01f;
        [SerializeField, Min(0.01f)] private float knifeEmbedDepth = 0.1f;
        [SerializeField, Range(0.05f, 0.5f)] private float embeddedKnifeScale = 0.45f;

        public int RequiredKnifeCount => requiredKnifeCount;
        public int InitialEmbeddedKnifeCount => initialEmbeddedKnifeCount;
        public float RotationSpeedDegreesPerSecond => rotationSpeedDegreesPerSecond;
        public float ProjectileSpeed => projectileSpeed;
        public float ThrowCooldown => throwCooldown;
        public float TargetRadius => targetRadius;
        public float CollisionAngleThreshold => collisionAngleThreshold;
        public float CollisionDistancePadding => collisionDistancePadding;
        public float CollisionSweepStepDistance => collisionSweepStepDistance;
        public float KnifeEmbedDepth => knifeEmbedDepth;
        public float EmbeddedKnifeScale => embeddedKnifeScale;

        public bool IsValid => requiredKnifeCount > 0 &&
                                initialEmbeddedKnifeCount >= 0 &&
                                rotationSpeedDegreesPerSecond != 0f &&
                                projectileSpeed > 0f &&
                                throwCooldown >= 0f &&
                                targetRadius > 0f &&
                                collisionAngleThreshold > 0f &&
                                collisionAngleThreshold <= 0.5f &&
                                collisionDistancePadding >= 0f && collisionDistancePadding <= 0.05f &&
                                collisionSweepStepDistance > 0f && collisionSweepStepDistance <= 0.1f &&
                                knifeEmbedDepth > 0f && knifeEmbedDepth < targetRadius &&
                                embeddedKnifeScale >= 0.05f && embeddedKnifeScale <= 0.5f;

        private void OnValidate()
        {
            requiredKnifeCount = Mathf.Max(1, requiredKnifeCount);
            initialEmbeddedKnifeCount = Mathf.Clamp(initialEmbeddedKnifeCount, 0, requiredKnifeCount);
            projectileSpeed = Mathf.Max(0.1f, projectileSpeed);
            throwCooldown = Mathf.Max(0f, throwCooldown);
            targetRadius = Mathf.Max(0.1f, targetRadius);
            collisionAngleThreshold = Mathf.Clamp(collisionAngleThreshold, 0.01f, 0.5f);
            collisionDistancePadding = Mathf.Clamp(collisionDistancePadding, 0f, 0.05f);
            collisionSweepStepDistance = Mathf.Clamp(collisionSweepStepDistance, 0.001f, 0.1f);
            knifeEmbedDepth = Mathf.Clamp(knifeEmbedDepth, 0.01f, Mathf.Max(0.01f, targetRadius * 0.5f));
            embeddedKnifeScale = Mathf.Clamp(embeddedKnifeScale, 0.05f, 0.5f);
        }
    }
}
