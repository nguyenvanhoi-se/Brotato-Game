using UnityEngine;

namespace BalancingTestEnemies
{
    /// <summary>
    /// Đẩy quái ra khỏi nhau để chúng không nằm chồng lên nhau.
    ///
    /// Collider của quái là Trigger (dùng cho đạn bắn trúng), nên vật lý không tự
    /// đẩy chúng ra. Script này tìm các con đang đứng sát và đẩy nhẹ mỗi con ra xa,
    /// đủ để tách hình mà không làm giật chuyển động đuổi Player.
    /// </summary>
    public class EnemySeparation : MonoBehaviour
    {
        [Tooltip("Bán kính tối thiểu giữa hai con. Nhỏ hơn mức này thì bị đẩy ra.")]
        [SerializeField, Min(0.1f)] private float radius = 0.7f;

        [Tooltip("Lực đẩy mỗi frame. Càng lớn càng tách nhanh nhưng dễ rung.")]
        [SerializeField, Min(0f)] private float pushStrength = 1.5f;

        [Tooltip("Bán kính thân dùng để không đẩy xuyên núi đá.")]
        [SerializeField, Min(0.1f)] private float wallRadius = 0.5f;

        private Rigidbody2D body;

        // Danh sách dùng chung, tránh cấp phát mỗi frame.
        private static readonly Collider2D[] hits = new Collider2D[16];

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
        }

        private void FixedUpdate()
        {
            if (body == null) return;

            // Chỉ đẩy khi máu còn, để xác chết không đẩy quái sống.
            EnemyHealth health = GetComponent<EnemyHealth>();
            if (health != null && health.CurrentHealth <= 0) return;

            Vector2 position = body.position;
            int count = Physics2D.OverlapCircle(position, radius, new ContactFilter2D().NoFilter(), hits);
            Vector2 push = Vector2.zero;

            for (int i = 0; i < count; i++)
            {
                Collider2D other = hits[i];
                if (other == null || other.attachedRigidbody == body) continue;
                if (other.GetComponentInParent<EnemyHealth>() == null) continue;

                Vector2 away = position - other.attachedRigidbody.position;
                float distance = away.magnitude;

                // Trùng khít hoàn toàn thì đẩy theo hướng ngẫu nhiên để tách ra.
                if (distance < 0.01f)
                {
                    away = Random.insideUnitCircle.normalized;
                    distance = 0.01f;
                }

                float overlap = (radius - distance) / radius;
                if (overlap > 0f) push += away.normalized * overlap;
            }

            if (push.sqrMagnitude > 0.0001f)
            {
                // Đẩy nhau nhưng vẫn né núi đá, không đẩy xuyên tường.
                EnemySteering.MoveAvoiding(body, push * pushStrength * Time.fixedDeltaTime,
                    wallRadius, GetInstanceID());
            }
        }
    }
}
