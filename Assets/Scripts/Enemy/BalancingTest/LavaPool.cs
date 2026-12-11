using UnityEngine;

namespace BalancingTestEnemies
{
    /// <summary>Bẫy dung nham đứng yên: tồn tại rồi nguội dần; chỉ đau khi ở trong hố.</summary>
    public class LavaPool : MonoBehaviour
    {
        public const float Radius = 1.1f;
        private int damage;
        private float tickInterval, nextTick, fadeAt, expiresAt;
        private SpriteRenderer view;
        private PlayerHealth player;

        public void Setup(float duration, int dmg, float interval)
        {
            damage = dmg;
            tickInterval = Mathf.Max(0.1f, interval);
            nextTick = Time.time;
            fadeAt = Time.time + Mathf.Max(0.1f, duration);
            expiresAt = fadeAt + 1f;
            view = GetComponent<SpriteRenderer>();
            player = FindFirstObjectByType<PlayerHealth>();
            if (view != null && view.sprite != null)
            {
                // Hình hố rộng đúng vùng gây sát thương, không lệ thuộc PPU ảnh.
                float width = Mathf.Max(0.01f, view.sprite.bounds.size.x);
                transform.localScale = Vector3.one * (Radius * 2f / width);
            }
            Destroy(gameObject, expiresAt - Time.time);
        }

        private void Update()
        {
            if (view != null)
            {
                float fade = Mathf.Clamp01(expiresAt - Time.time);
                view.color = new Color(1f, 1f, 1f, fade);
            }
            // Pha nguội chỉ là hình ảnh, không còn gây sát thương ẩn.
            if (Time.time >= fadeAt || Time.time < nextTick || player == null) return;
            if (Vector2.Distance(transform.position, player.transform.position) > Radius) return;
            player.TakeCombatDamage(damage, transform.position);
            nextTick = Time.time + tickInterval;
        }
    }
}
