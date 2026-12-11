using UnityEngine;

namespace BalancingTestEnemies
{
    /// <summary>Thân lửa có sóng chạy từ miệng ra đầu nón, không rung cả tấm ảnh.</summary>
    public class FireConeVfx : MonoBehaviour
    {
        [SerializeField, Range(0f, 0.2f)] private float ripple = 0.06f;
        [SerializeField, Min(1f)] private float flowSpeed = 18f;
        private const int Columns = 24;
        private const int Rows = 4;
        private Mesh mesh;
        private Material material;
        private Vector3[] vertices;
        private float width, height, duration, elapsed;

        public void Setup(Sprite sprite, float lifeTime, Vector3 mouth,
                          Quaternion rotation, float scale)
        {
            if (sprite == null) { Destroy(gameObject); return; }
            transform.SetPositionAndRotation(mouth, rotation);
            duration = Mathf.Max(0.05f, lifeTime);
            width = sprite.rect.width / sprite.pixelsPerUnit * scale;
            height = sprite.rect.height / sprite.pixelsPerUnit * scale;
            vertices = new Vector3[(Columns + 1) * (Rows + 1)];
            var uv = new Vector2[vertices.Length];
            var triangles = new int[Columns * Rows * 6];
            Rect rect = sprite.textureRect;
            for (int y = 0; y <= Rows; y++)
            for (int x = 0; x <= Columns; x++)
                uv[y * (Columns + 1) + x] = new Vector2(
                    (rect.x + rect.width * x / Columns) / sprite.texture.width,
                    (rect.y + rect.height * y / Rows) / sprite.texture.height);
            int index = 0;
            for (int y = 0; y < Rows; y++)
            for (int x = 0; x < Columns; x++)
            {
                int a = y * (Columns + 1) + x, b = a + Columns + 1;
                triangles[index++] = a; triangles[index++] = b; triangles[index++] = a + 1;
                triangles[index++] = a + 1; triangles[index++] = b; triangles[index++] = b + 1;
            }
            mesh = new Mesh { name = "FlowingFireCone" };
            mesh.MarkDynamic();
            Deform(0f);
            mesh.uv = uv;
            mesh.triangles = triangles;
            gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = gameObject.AddComponent<MeshRenderer>();
            renderer.sortingOrder = 100;
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null)
            {
                Debug.LogError("[Golem] Missing Sprites/Default shader.");
                Destroy(gameObject);
                return;
            }
            material = new Material(shader);
            material.mainTexture = sprite.texture;
            renderer.sharedMaterial = material;
        }

        // UV giữ nguyên; chỉ biến dạng lưới. u=0 luôn cố định tại miệng.
        private void Deform(float time)
        {
            float grow = Mathf.Lerp(0.2f, 1f, Mathf.SmoothStep(0f, 1f, time / 0.1f));
            for (int y = 0; y <= Rows; y++)
            for (int x = 0; x <= Columns; x++)
            {
                float u = x / (float)Columns, v = y / (float)Rows - 0.5f;
                float wave = u * ripple * height * Mathf.Sin(u * 15f - time * flowSpeed);
                float flutter = 1f + u * 0.12f * Mathf.Sin(u * 23f - time * flowSpeed * 1.7f);
                vertices[y * (Columns + 1) + x] = new Vector3(
                    u * width * grow, v * height * flutter + wave, 0f);
            }
            mesh.vertices = vertices;
            mesh.RecalculateBounds();
        }

        /// <summary>Vùng nón trong hệ trục của CHÍNH VFX, cùng gợn sóng đang vẽ.</summary>
        public bool ContainsPoint(Vector3 world)
        {
            if (vertices == null || mesh == null || elapsed >= duration) return false;
            Vector3 local = transform.InverseTransformPoint(world);
            float length = vertices[Columns].x;
            if (length <= 0f || local.x <= 0f || local.x > length) return false;
            float u = local.x / length;
            // Nội suy gợn sóng theo cùng cột mesh thay vì tính lại bằng hướng Player.
            float column = u * Columns;
            int left = Mathf.Min(Mathf.FloorToInt(column), Columns - 1);
            float blend = column - left;
            int centerRow = (Rows / 2) * (Columns + 1);
            float center = Mathf.Lerp(vertices[centerRow + left].y,
                vertices[centerRow + left + 1].y, blend);
            float top = Mathf.Lerp(vertices[Rows * (Columns + 1) + left].y,
                vertices[Rows * (Columns + 1) + left + 1].y, blend);
            // ponytail: nón nội tiếp ảnh lửa, không tính pixel alpha; ưu tiên không
            // gây hit ở vùng trong suốt. Dùng outline/alpha mask nếu đổi artwork.
            float halfWidth = (top - center) * u * 0.8f;
            return Mathf.Abs(local.y - center) <= halfWidth;
        }

        private void Update()
        {
            if (mesh == null || material == null) return;
            elapsed += Time.deltaTime;
            Deform(elapsed);
            float fade = Mathf.Clamp01((duration - elapsed) / 0.15f);
            material.color = new Color(1f, 1f, 1f, fade);
            if (elapsed >= duration) Destroy(gameObject);
        }

        private void OnDestroy()
        {
            if (Application.isPlaying) { Destroy(mesh); Destroy(material); }
            else { DestroyImmediate(mesh); DestroyImmediate(material); }
        }
    }
}
