using System.Collections;
using UnityEngine;

namespace BalancingTestEnemies
{
    /// <summary>Biên nguy hiểm cố định; vòng đếm ngược khép vào rồi băng trồi lên.</summary>
    public class YetiFreezeZone : MonoBehaviour
    {
        private float radius, warningTime, freezeDuration, startTime;
        private Sprite prisonSprite;
        private PlayerHealth player;
        private SpriteRenderer view, countdown;
        private Vector3 startScale;
        private bool resolved;

        public void Setup(Vector2 center, float zoneRadius, float warning, float freeze, Sprite prison)
        {
            transform.position = center;
            radius = Mathf.Max(0.5f, zoneRadius);
            warningTime = Mathf.Max(0.1f, warning);
            freezeDuration = Mathf.Max(0.1f, freeze);
            prisonSprite = prison;
            startTime = Time.time;
            view = GetComponent<SpriteRenderer>();
            startScale = transform.localScale;
            player = FindFirstObjectByType<PlayerHealth>();

            if (view != null && view.sprite != null)
            {
                var ring = new GameObject("Countdown");
                ring.transform.SetParent(transform, false);
                countdown = ring.AddComponent<SpriteRenderer>();
                countdown.sprite = view.sprite;
                countdown.sortingOrder = view.sortingOrder + 1;
            }
        }

        private void Update()
        {
            if (resolved) return;
            float progress = Mathf.Clamp01((Time.time - startTime) / warningTime);
            // Biên ngoài không co lại: hình ảnh luôn khớp bán kính kiểm tra trúng.
            if (view != null) view.color = new Color(0.6f, 0.85f, 1f, 0.45f + progress * 0.4f);
            if (countdown != null)
            {
                countdown.transform.localScale = Vector3.one * Mathf.Lerp(1f, 0.12f, progress);
                countdown.transform.localRotation = Quaternion.Euler(0f, 0f, progress * 60f);
                countdown.color = new Color(0.85f, 0.97f, 1f, 0.55f * (1f - progress));
            }
            if (progress < 1f) return;
            resolved = true;
            if (player != null && Vector2.Distance(player.transform.position, transform.position) <= radius)
            {
                player.FreezeCombatMovement(freezeDuration);
                StartCoroutine(Prison());
            }
            else StartCoroutine(Dissolve());
        }

        private IEnumerator Dissolve()
        {
            for (float age = 0f; age < 0.2f; age += Time.deltaTime)
            {
                if (view != null) view.color = new Color(0.7f, 0.9f, 1f, 1f - age / 0.2f);
                yield return null;
            }
            Destroy(gameObject);
        }

        private IEnumerator Prison()
        {
            if (view != null) view.enabled = false;
            if (countdown != null) countdown.enabled = false;
            // Dùng chính zone làm chủ vòng đời: không để lồng băng mồ côi.
            var ice = new GameObject("IcePrison");
            ice.transform.SetParent(transform, false);
            ice.transform.position = player.transform.position;
            var sr = ice.AddComponent<SpriteRenderer>();
            sr.sprite = prisonSprite;
            sr.sortingOrder = 150;
            float scale = prisonSprite != null ? 2.6f / Mathf.Max(0.01f, prisonSprite.bounds.size.x) : 1f;
            // Zone đã scale để phủ vòng; đặt world scale của băng độc lập với vòng.
            Vector3 full = new Vector3(scale / startScale.x, scale / startScale.y, 1f);
            for (float age = 0f; age < freezeDuration; age += Time.deltaTime)
            {
                float emerge = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(age / 0.14f));
                float fade = Mathf.Clamp01((freezeDuration - age) / 0.2f);
                ice.transform.localScale = new Vector3(full.x * Mathf.Lerp(0.8f, 1f, emerge),
                    full.y * Mathf.Lerp(0.15f, 1f, emerge), 1f);
                sr.color = new Color(1f, 1f, 1f, emerge * fade);
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}
