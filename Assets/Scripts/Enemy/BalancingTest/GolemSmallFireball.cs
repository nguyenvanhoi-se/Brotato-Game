using UnityEngine;

namespace BalancingTestEnemies
{
    /// <summary>Cầu lửa nhỏ bắn toả ra từ quả lớn, gây sát thương một lần rồi biến mất.</summary>
    public class GolemSmallFireball : MonoBehaviour
    {
        private const float Speed = 6f;
        private const float LifeTime = 1.2f;
        private const float HitRadius = 0.5f;

        private Vector2 direction;
        private int damage;
        private bool hit;

        public void Setup(Vector2 dir, int dmg)
        {
            direction = dir.normalized;
            damage = dmg;
            Destroy(gameObject, LifeTime);
        }

        private void Update()
        {
            if (hit) return;

            transform.position += (Vector3)(direction * (Speed * Time.deltaTime));

            PlayerHealth found = FindFirstObjectByType<PlayerHealth>();
            GameObject playerObject = found != null ? found.gameObject : null;
            if (playerObject == null) return;

            if (Vector2.Distance(transform.position, playerObject.transform.position) > HitRadius) return;

            PlayerHealth health = playerObject.GetComponent<PlayerHealth>();
            if (health != null) health.TakeCombatDamage(damage, transform.position);

            hit = true;
            Destroy(gameObject);
        }
    }
}
