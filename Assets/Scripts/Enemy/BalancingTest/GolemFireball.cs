using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BalancingTestEnemies
{
    /// <summary>
    /// Cầu lửa Golem ném ra. Bay tới đích rồi vỡ thành các cầu nhỏ bắn toả ra,
    /// đồng thời để lại hố dung nham gây sát thương trong vài giây.
    /// </summary>
    public class GolemFireball : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float speed = 7f;
        [SerializeField, Min(1)] private int impactDamage = 25;
        [SerializeField, Min(1)] private int smallDamage = 12;
        [SerializeField, Min(0.1f)] private float poolDuration = 4f;
        [SerializeField, Min(1)] private int poolDamage = 8;
        [SerializeField, Min(0.1f)] private float poolTickInterval = 0.6f;

        [Tooltip("Sprite cầu lửa nhỏ.")]
        [SerializeField] private Sprite smallBallSprite;
        [Tooltip("Sprite hố dung nham.")]
        [SerializeField] private Sprite poolSprite;

        private Vector2 destination;
        private bool launched;

        public void Launch(Vector2 target, Sprite smallBall, Sprite pool)
        {
            destination = target;
            smallBallSprite = smallBall;
            poolSprite = pool;
            launched = true;
        }

        private void Update()
        {
            if (!launched) return;

            Vector2 position = transform.position;
            Vector2 toTarget = destination - position;

            // Trúng Player giữa đường thì nổ ngay tại đó — cầu lớn gây sát thương
            // lần đầu, cầu nhỏ toả ra gây sát thương tiếp nếu trúng.
            PlayerHealth player = FindPlayer();
            if (player != null &&
                Vector2.Distance(position, player.transform.position) <= 0.9f)
            {
                transform.position = player.transform.position;
                StartCoroutine(Shatter());
                return;
            }

            if (toTarget.magnitude <= speed * Time.deltaTime)
            {
                transform.position = destination;
                StartCoroutine(Shatter());
                return;
            }

            transform.position = position + toTarget.normalized * (speed * Time.deltaTime);
        }

        // Nổ: gây sát thương tại điểm nổ, bắn 6 cầu nhỏ, để lại hố gần Player.
        private IEnumerator Shatter()
        {
            launched = false;

            PlayerHealth player = FindPlayer();
            if (player != null && Vector2.Distance(transform.position, player.transform.position) <= 1.4f)
            {
                player.TakeCombatDamage(impactDamage, transform.position);
            }

            // Sáu cầu nhỏ toả đều.
            for (int i = 0; i < 6; i++)
            {
                float angle = i * 60f * Mathf.Deg2Rad;
                Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                SpawnSmallBall(dir);
            }

            SpawnPool(player);

            // Ẩn quả to, các mảnh con tự lo phần còn lại.
            var renderer = GetComponent<SpriteRenderer>();
            if (renderer != null) renderer.enabled = false;

            yield return new WaitForSeconds(0.4f);
            Destroy(gameObject);
        }

        private void SpawnSmallBall(Vector2 direction)
        {
            var go = new GameObject("Fireball_Small");
            go.transform.SetParent(transform.parent, true);
            go.transform.position = transform.position;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = smallBallSprite;
            sr.sortingOrder = 20;

            var ball = go.AddComponent<GolemSmallFireball>();
            ball.Setup(direction, smallDamage);
        }

        // Hố là bẫy gần Player, không phải sát thương tự động dưới chân.
        private void SpawnPool(PlayerHealth player)
        {
            if (player == null) return;
            MapManager map = FindFirstObjectByType<MapManager>();
            Vector3 position = Vector3.zero;
            bool placed = false;
            for (int attempt = 0; attempt < 24; attempt++)
            {
                float angle = Random.Range(0f, Mathf.PI * 2f);
                float distance = Random.Range(2.5f, 4f);
                position = player.transform.position +
                    new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * distance;
                if (map != null)
                {
                    Rect bounds = map.PlayableArea;
                    if (position.x - LavaPool.Radius < bounds.xMin ||
                        position.x + LavaPool.Radius > bounds.xMax ||
                        position.y - LavaPool.Radius < bounds.yMin ||
                        position.y + LavaPool.Radius > bounds.yMax) continue;
                }
                bool blocked = false;
                foreach (Collider2D collider in Physics2D.OverlapCircleAll(position, LavaPool.Radius))
                    if (collider.enabled && !collider.isTrigger) { blocked = true; break; }
                if (blocked) continue;
                placed = true;
                break;
            }
            // Không có chỗ hợp lệ thì bỏ hố, không ép xuống chân Player.
            if (!placed) return;

            var go = new GameObject("LavaPool");
            go.transform.SetParent(transform.parent, true);
            go.transform.position = position;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = poolSprite;
            sr.sortingOrder = 5;   // dưới quái, trên nền

            var pool = go.AddComponent<LavaPool>();
            pool.Setup(poolDuration, poolDamage, poolTickInterval);
        }

        private static PlayerHealth FindPlayer()
        {
            PlayerHealth found = FindFirstObjectByType<PlayerHealth>();
            GameObject playerObject = found != null ? found.gameObject : null;
            return playerObject != null ? playerObject.GetComponent<PlayerHealth>() : null;
        }
    }
}
