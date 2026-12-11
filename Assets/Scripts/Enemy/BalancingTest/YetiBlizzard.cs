using System.Collections.Generic;
using UnityEngine;

namespace BalancingTestEnemies
{
    /// <summary>
    /// Bão tuyết toàn map, vẽ hoàn toàn bằng code — không asset, không Animator.
    ///
    /// Ba lớp tạo cảm giác bão thật:
    ///   1. Sương trắng mờ phủ kín map (một sprite gradient, alpha thấp).
    ///   2. Hạt tuyết lớn ở gần: to, nhanh, đậm, có vệt kéo.
    ///   3. Hạt tuyết nhỏ ở xa: li ti, chậm, mờ.
    /// Gió thổi chéo nên mọi hạt đều trôi ngang, tạo vệt nghiêng như mưa tuyết.
    /// </summary>
    public class YetiBlizzard : MonoBehaviour
    {
        [SerializeField, Min(0)] private int largeFlakes = 90;
        [SerializeField, Min(0)] private int smallFlakes = 320;
        [SerializeField, Min(0)] private int tinyFlakes = 420;
        [SerializeField, Min(0.5f)] private float fallSpeed = 11f;
        [SerializeField, Min(0f)] private float windSpeed = 7f;
        [SerializeField, Range(0f, 1f)] private float fogOpacity = 0.28f;
        [SerializeField, Range(0f, 1f)] private float flakeOpacity = 0.9f;

        private static Sprite fogSprite;
        private static Sprite dotSprite;

        private struct Flake
        {
            public Transform Body;
            public SpriteRenderer View;
            public Vector2 Speed;
            public float SwayPhase;
            public float SwayAmount;
            public float Opacity;
        }

        private readonly List<Flake> flakes = new List<Flake>();
        private float minX, maxX, minY, maxY;
        private SpriteRenderer fog;
        private float startedAt, visualDuration;

        public void Setup(float duration, float centerX, float halfWidth, float halfHeight)
        {
            startedAt = Time.time;
            visualDuration = Mathf.Max(0.01f, duration);
            minX = centerX - halfWidth;
            maxX = centerX + halfWidth;
            minY = -halfHeight;
            maxY = halfHeight;

            CreateFog(centerX, halfWidth * 2f, halfHeight * 2f);
            SpawnFlakes(largeFlakes, 0);
            SpawnFlakes(smallFlakes, 1);
            SpawnFlakes(tinyFlakes, 2);

            Destroy(gameObject, visualDuration);
        }

        // Lớp sương: 1 sprite gradient trắng, alpha thấp, phủ kín map.
        private void CreateFog(float centerX, float width, float height)
        {
            var go = new GameObject("Fog");
            go.transform.SetParent(transform, false);
            go.transform.position = new Vector3(centerX, 0f, 0f);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = GetFogSprite();
            sr.color = new Color(0.82f, 0.90f, 1f, 0f);
            sr.sortingOrder = 250;                                 // dưới hạt tuyết

            // Sprite 32px tạo với PPU 32 -> rộng đúng 1 unit. Scale = kích thước map.
            go.transform.localScale = new Vector3(width, height, 1f);
            fog = sr;
        }

        /// <summary>Spawn một lớp hạt. tier: 0 = lớn, 1 = vừa, 2 = li ti.</summary>
        private void SpawnFlakes(int count, int tier)
        {
            Sprite sprite = GetDotSprite();

            // Mỗi lớp khác cỡ và độ đậm để có chiều sâu.
            float minSize, maxSize, minAlpha, maxAlpha;
            int order;
            switch (tier)
            {
                case 0:  // gần: to, đậm
                    minSize = 0.10f; maxSize = 0.20f;
                    minAlpha = 0.80f; maxAlpha = 1f;
                    order = 320;
                    break;
                case 1:  // giữa
                    minSize = 0.05f; maxSize = 0.10f;
                    minAlpha = 0.45f; maxAlpha = 0.75f;
                    order = 310;
                    break;
                default: // xa: li ti, mờ
                    minSize = 0.025f; maxSize = 0.05f;
                    minAlpha = 0.20f; maxAlpha = 0.45f;
                    order = 300;
                    break;
            }

            for (int i = 0; i < count; i++)
            {
                var go = new GameObject("Flake");
                go.transform.SetParent(transform, false);

                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = sprite;
                sr.sortingOrder = order;

                float size = Random.Range(minSize, maxSize);

                // Kéo dài theo chiều rơi cho thành vệt, không phải chấm tròn.
                go.transform.localScale = new Vector3(size, size * Random.Range(1.5f, 3f), 1f);

                float opacity = flakeOpacity * Random.Range(minAlpha, maxAlpha);
                sr.color = new Color(1f, 1f, 1f, 0f);

                go.transform.position = new Vector3(
                    Random.Range(minX, maxX), Random.Range(minY, maxY), 0f);

                // Nghiêng vệt theo hướng gió cho khớp chuyển động.
                float tilt = Mathf.Atan2(-fallSpeed, -windSpeed) * Mathf.Rad2Deg;
                go.transform.rotation = Quaternion.Euler(0f, 0f, tilt + 90f);

                // Lớp xa rơi chậm hơn -> cảm giác ở xa.
                float speedScale = tier == 0 ? Random.Range(0.95f, 1.3f)
                                 : tier == 1 ? Random.Range(0.6f, 0.9f)
                                             : Random.Range(0.35f, 0.6f);

                flakes.Add(new Flake
                {
                    Body = go.transform,
                    View = sr,
                    Speed = new Vector2(
                        -windSpeed * Random.Range(0.7f, 1.3f),
                        -fallSpeed * speedScale),
                    SwayPhase = Random.Range(0f, 6.28f),
                    SwayAmount = Random.Range(0.3f, 1.2f),
                    Opacity = opacity
                });
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            float t = Time.time;
            float age = t - startedAt;
            float fadeTime = Mathf.Min(0.3f, visualDuration * 0.5f);
            float fade = Mathf.SmoothStep(0f, 1f,
                Mathf.Min(age, visualDuration - age) / fadeTime);
            float gust = 1f + 0.22f * Mathf.Sin(age * 2.4f);
            if (fog != null) fog.color = new Color(0.82f, 0.90f, 1f, fogOpacity * fade);

            for (int i = 0; i < flakes.Count; i++)
            {
                if (flakes[i].Body == null) continue;

                Vector3 p = flakes[i].Body.position;

                // Trôi chéo + lắc nhẹ ngang cho tự nhiên.
                float sway = Mathf.Sin(t * 2f + flakes[i].SwayPhase) * flakes[i].SwayAmount;
                p.x += (flakes[i].Speed.x * gust + sway) * dt;
                p.y += flakes[i].Speed.y * dt;

                // Quấn qua biên đối diện ngay, không để hạt nằm ngoài map gây khoảng trống.
                p.x = minX + Mathf.Repeat(p.x - minX, maxX - minX);
                p.y = minY + Mathf.Repeat(p.y - minY, maxY - minY);

                flakes[i].Body.position = p;
                flakes[i].View.color = new Color(1f, 1f, 1f, flakes[i].Opacity * fade);
            }
        }

        // ---- Texture sinh bằng code ----

        // Chấm tròn mềm: tâm đậm, rìa trong suốt.
        private static Sprite GetDotSprite()
        {
            if (dotSprite != null) return dotSprite;

            const int s = 8;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            var px = new Color32[s * s];
            float half = (s - 1) * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(half, half)) / half;
                float a = Mathf.Clamp01(1f - d * d);       // mềm dần ra rìa
                px[y * s + x] = new Color32(255, 255, 255, (byte)(255 * a));
            }

            tex.SetPixels32(px);
            tex.Apply();
            dotSprite = Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), s);
            return dotSprite;
        }

        // Sương: gradient nhẹ, không đều, tránh cảm giác tấm phim phẳng.
        private static Sprite GetFogSprite()
        {
            if (fogSprite != null) return fogSprite;

            const int s = 32;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            var px = new Color32[s * s];
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float nx = x / (float)(s - 1);
                float ny = y / (float)(s - 1);

                // Nhiễu mịn bằng sin nhiều tần số -> mảng sương loang lổ.
                float n =
                    Mathf.Sin(nx * 6.3f + ny * 2.1f) * 0.5f +
                    Mathf.Sin(ny * 9.7f - nx * 3.4f) * 0.35f +
                    Mathf.Sin((nx + ny) * 17.3f) * 0.15f;
                n = (n + 1f) * 0.5f;

                byte a = (byte)(255 * Mathf.Clamp01(0.45f + n * 0.55f));
                px[y * s + x] = new Color32(255, 255, 255, a);
            }

            tex.SetPixels32(px);
            tex.Apply();
            fogSprite = Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), s);
            return fogSprite;
        }
    }
}
