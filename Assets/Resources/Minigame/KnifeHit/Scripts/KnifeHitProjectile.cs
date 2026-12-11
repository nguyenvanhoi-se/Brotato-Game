using UnityEngine;

namespace MiniGames.KnifeHit
{
    public sealed class KnifeHitProjectile : MonoBehaviour
    {
        private float speed;
        private bool initialized;
        private bool ended;
        private SpriteRenderer spriteRenderer;
        private KnifeHitCollision.BladeShape bladeShape;

        public Vector3 PreviousPosition { get; private set; }
        public Vector3 CurrentPosition { get; private set; }
        public bool IsFlying => initialized && !ended;
        public KnifeHitCollision.BladeShape BladeShape
        {
            get
            {
                CacheBladeShape();
                return bladeShape;
            }
        }
        public bool HasBladeShape
        {
            get
            {
                CacheBladeShape();
                return spriteRenderer != null && spriteRenderer.sprite != null &&
                       bladeShape.TipOffset.y > bladeShape.BaseOffset.y && bladeShape.HalfWidth > 0f;
            }
        }

        private void Awake()
        {
            CacheBladeShape();
        }

        public void Initialize(float movementSpeed)
        {
            if (movementSpeed <= 0f)
                throw new System.ArgumentOutOfRangeException(nameof(movementSpeed), "Projectile speed must be positive.");
            if (!HasBladeShape) CacheBladeShape();
            if (!HasBladeShape)
                throw new System.InvalidOperationException("Projectile SpriteRenderer needs a valid Sprite blade shape.");

            speed = movementSpeed;
            PreviousPosition = transform.position;
            CurrentPosition = transform.position;
            initialized = true;
            ended = false;
            enabled = true;
        }

        private void Update()
        {
            if (!initialized || ended) return;

            PreviousPosition = transform.position;
            transform.position += Vector3.up * (speed * Time.unscaledDeltaTime);
            CurrentPosition = transform.position;
        }

        public KnifeHitCollision.BladeSegment GetWorldBladeAt(float interpolation)
        {
            Vector3 rootPosition = Vector3.Lerp(PreviousPosition, CurrentPosition, Mathf.Clamp01(interpolation));
            Vector3 worldBase = rootPosition + transform.TransformVector(bladeShape.BaseOffset);
            Vector3 worldTip = rootPosition + transform.TransformVector(bladeShape.TipOffset);
            float worldHalfWidth = transform.TransformVector(new Vector3(bladeShape.HalfWidth, 0f, 0f)).magnitude;
            return new KnifeHitCollision.BladeSegment(worldBase, worldTip, worldHalfWidth);
        }

        public KnifeHitCollision.BladeSegment GetWorldBladePartAt(int partIndex, float interpolation)
        {
            KnifeHitCollision.BladeSegment part = bladeShape.GetPart(partIndex);
            Vector3 rootPosition = Vector3.Lerp(PreviousPosition, CurrentPosition, Mathf.Clamp01(interpolation));
            Vector3 worldBase = rootPosition + transform.TransformVector(part.Base);
            Vector3 worldTip = rootPosition + transform.TransformVector(part.Tip);
            float worldRadius = transform.TransformVector(new Vector3(part.Radius, 0f, 0f)).magnitude;
            return new KnifeHitCollision.BladeSegment(worldBase, worldTip, worldRadius);
        }

        public Vector3 GetWorldRootAt(float interpolation) =>
            Vector3.Lerp(PreviousPosition, CurrentPosition, Mathf.Clamp01(interpolation));

        public Vector3 GetWorldTipAt(float interpolation) => GetWorldBladeAt(interpolation).Tip;

        public Quaternion WorldRotation => transform.rotation;

        public bool StopFlight()
        {
            if (!initialized || ended) return false;
            ended = true;
            enabled = false;
            return true;
        }

        private void CacheBladeShape()
        {
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
            Sprite sprite = spriteRenderer != null ? spriteRenderer.sprite : null;
            if (sprite == null) return;
            bladeShape = KnifeHitCollision.BladeShape.FromSprite(sprite);
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (!HasBladeShape) return;
            Gizmos.color = Color.yellow;
            for (int i = 0; i < bladeShape.PartCount; i++)
            {
                KnifeHitCollision.BladeSegment current = GetWorldBladePartAt(i, 1f);
                Gizmos.DrawLine(current.Base, current.Tip);
            }
            if (initialized)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawLine(GetWorldTipAt(0f), GetWorldTipAt(1f));
            }
        }
#endif
    }
}
