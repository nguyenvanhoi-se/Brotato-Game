using System.Collections;
using UnityEngine;

namespace BalancingTestEnemies
{
    /// <summary>
    /// Hiệu ứng một lần: hiện sprite rồi phóng to + mờ dần rồi tự xoá.
    ///
    /// Trước đây VFX chiêu chỉ là sprite tĩnh bật/tắt -> trông cứng đơ. Script này
    /// cho nó "bung ra" và tan dần, rẻ hơn nhiều so với làm animation clip.
    ///
    /// Dùng cho cả tia lửa Golem, vòng tuyết Yeti, hiệu ứng hồi máu...
    /// </summary>
    public class BurstVfx : MonoBehaviour
    {
        private SpriteRenderer view;
        private float duration;
        private float elapsed;
        private Vector3 startScale;
        private Vector3 endScale;
        private float startAlpha;

        /// <summary>
        /// sprite: hình hiệu ứng. duration: sống bao lâu. growTo: scale cuối
        /// (1 = giữ nguyên, 1.4 = nở ra 40%). fadeFrom: độ đậm ban đầu.
        /// </summary>
        public void Setup(Sprite sprite, float duration, float growTo = 1.25f,
                          float fadeFrom = 1f, int sortingOrder = 100)
        {
            view = GetComponent<SpriteRenderer>();
            if (view == null) view = gameObject.AddComponent<SpriteRenderer>();

            view.sprite = sprite;
            view.sortingOrder = sortingOrder;
            view.color = new Color(1f, 1f, 1f, fadeFrom);

            this.duration = Mathf.Max(0.05f, duration);
            startAlpha = fadeFrom;
            startScale = transform.localScale;
            endScale = startScale * Mathf.Max(0.01f, growTo);
        }

        private void Update()
        {
            if (view == null) return;

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            // Nở ra nhanh lúc đầu, chậm dần về cuối.
            float ease = 1f - (1f - t) * (1f - t);
            transform.localScale = Vector3.Lerp(startScale, endScale, ease);

            // Mờ dần theo thời gian.
            view.color = new Color(1f, 1f, 1f, Mathf.Lerp(startAlpha, 0f, t));

            if (t >= 1f) Destroy(gameObject);
        }
    }
}
