using System.Collections;
using UnityEngine;

namespace BalancingTestEnemies
{
    /// <summary>
    /// Trùm Golem Dung Nham (map 3, 3 mạng). Ba chiêu:
    ///
    ///   1. Phun lửa hình nón    — hồi 3s  (ĐÒN THƯỜNG, dùng nhiều nhất)
    ///   2. Hồi máu              — hồi 15s, chỉ dùng khi máu dưới 60%
    ///   3. Ném cầu lửa          — hồi 6s,  cầu vỡ thành 6 quả nhỏ + hố dung nham
    ///
    /// Golem không có đòn chém thường: khạc lửa là đòn chủ lực, hồi ngắn nhất
    /// nên xuất hiện nhiều nhất. Chỉ khạc được khi Player trong tầm nón.
    /// </summary>
    [RequireComponent(typeof(EnemyHealth))]
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(Rigidbody2D))]
    public class LavaGolemBossAI : MonoBehaviour
    {
        [Header("Tầm")]
        [Tooltip("Chiều dài cú khạc lửa (cũng là tầm sát thương).")]
        [SerializeField, Min(1f)] private float coneLength = 8f;
        [Tooltip("Hồi chiêu khạc lửa.")]
        [SerializeField, Min(0.1f)] private float coneCooldown = 4f;
        [Tooltip("Ngoài tầm khạc lửa và trong tầm này thì ném cầu lửa (chiêu xa).")]
        [SerializeField, Min(2f)] private float throwRange = 14f;
        [Tooltip("Hồi chiêu ném cầu lửa.")]
        [SerializeField, Min(0.1f)] private float throwCooldown = 6f;

        [Header("Sát thương")]
        [SerializeField, Min(1)] private int coneDamage = 40;
        [SerializeField, Min(1)] private int throwDamage = 25;

        [Header("Hồi chiêu (giây)")]
        [SerializeField, Min(0.1f)] private float healCooldown = 15f;


        [Header("Hồi máu")]
        [Tooltip("Chỉ hồi khi máu dưới tỉ lệ này.")]
        [SerializeField, Range(0.1f, 1f)] private float healThreshold = 0.6f;
        [Tooltip("Hồi bao nhiêu phần trăm máu tối đa.")]
        [SerializeField, Range(0.05f, 1f)] private float healAmount = 0.3f;

        [Header("Hiệu ứng")]
        [SerializeField] private Sprite coneVfx;
        [SerializeField] private Sprite healVfx;
        [SerializeField] private Sprite fireballVfx;
        [SerializeField] private Sprite smallBallSprite;
        [SerializeField] private Sprite lavaPoolSprite;
        [SerializeField, Min(0.05f)] private float vfxDuration = 1.0f;

        [Header("Vị trí miệng")]
        [Tooltip("Miệng Golem, toạ độ LOCAL (tự nhân scale 2 khi dùng). " +
                 "X = nhô về phía Player, Y = cao từ mặt đất lên.")]
        [SerializeField] private Vector2 mouthOffset = new Vector2(0.45f, 1.45f);

        [Header("Tay ném cầu lửa")]
        [Tooltip("Toạ độ local từ chân tới bàn tay đưa ra trước trong pose ném.")]
        [SerializeField] private Vector2 throwHandOffset = new Vector2(0.92f, 1.45f);

        private EnemyHealth health;
        private Animator animator;
        private Rigidbody2D body;
        private SpriteRenderer view;
        private EnemyController movement;

        private Transform player;
        private PlayerHealth playerHealth;

        private float nextCone;
        private float nextHeal;
        private float nextThrow;
        private bool busy;
        private bool healedThisLife;
        private int basicStreak;
        private int currentState;

        private static readonly int IdleState = Animator.StringToHash("Idle");
        private static readonly int WalkState = Animator.StringToHash("Walk");
        private static readonly int ConeState = Animator.StringToHash("Skill1_ConeFire");
        private static readonly int HealState = Animator.StringToHash("Skill2_Heal");
        private static readonly int ThrowState = Animator.StringToHash("Skill3_Throw");

        private void Awake()
        {
            health = GetComponent<EnemyHealth>();
            animator = GetComponent<Animator>();
            body = GetComponent<Rigidbody2D>();
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            view = GetComponentInChildren<SpriteRenderer>();
            movement = GetComponent<EnemyController>();

            // EnemyMeleeAttack ghi đè animation mỗi frame, giết animation chiêu.
            EnemyMeleeAttack oldMelee = GetComponent<EnemyMeleeAttack>();
            if (oldMelee != null) oldMelee.enabled = false;

            // Tìm Player qua component, KHÔNG dùng tag: Player trong dự án là
            // "Untagged" và tag "Player" chưa được tạo, nên FindGameObjectWithTag
            // luôn trả null -> AI không bao giờ chạy chiêu.
            playerHealth = FindFirstObjectByType<PlayerHealth>();
            if (playerHealth != null) player = playerHealth.transform;

            // Dừng khi đã vào tầm khạc lửa, không đè lên Player. Dùng coneLength
            // (không phải throwRange) để Golem còn lao tới được.
            if (movement != null) movement.SetStopDistance(coneLength * 0.8f);
            health.LifeLost += OnLifeLost;
        }

        private void Start()
        {
            // EnemyMeleeAttack.Awake vẫn có thể chạy sau Awake của boss dù bị tắt.
            // Chốt lại sau toàn bộ Awake để ngưỡng dừng khớp ngưỡng Walk/Idle.
            if (movement != null) movement.SetStopDistance(coneLength * 0.8f);
        }

        private void OnDestroy()
        {
            if (health != null) health.LifeLost -= OnLifeLost;
        }

        private void OnLifeLost(int livesLeft)
        {
            nextCone = nextHeal = nextThrow = 0f;
            // Mỗi mạng chỉ được hồi máu một lần.
            healedThisLife = false;
            basicStreak = 0;
        }

        private void Update()
        {
            if (player == null || health == null || health.CurrentHealth <= 0) return;

            if (view != null) view.flipX = player.position.x < transform.position.x;

            if (busy) return;

            float distance = Vector2.Distance(transform.position, player.position);

            // stopDistance đặt = coneLength*0.8, nên Yeti/Golem chỉ dừng khi đã vào
            // tầm khạc. Ngoài khoảng đó mà phát Idle thì EnemyController vẫn đẩy tới
            // -> nhân vật trượt. Vì vậy: còn phải đi thì Walk, dừng hẳn mới Idle.
            float stopAt = coneLength * 0.8f;
            bool stillWalking = distance > stopAt;

            // Hồi máu ưu tiên cao nhất khi máu thấp.
            if (!healedThisLife && Time.time >= nextHeal &&
                health.CurrentHealth <= health.MaxHealth * healThreshold)
            {
                StartCoroutine(Heal());
                return;
            }

            // Đòn thường là khạc lửa. Nó chỉ với tới coneLength nên khi Player ở xa
            // vẫn phải giữ được vai trò chủ lực: dùng 2 lượt liền (Golem tự lao vào
            // nhờ di chuyển) rồi mới nhường 1 lượt cho cầu lửa đã hồi.
            bool coneReady = distance <= coneLength && Time.time >= nextCone;
            bool throwReady = distance <= throwRange && Time.time >= nextThrow;

            if (basicStreak >= 2 && throwReady)
            {
                basicStreak = 0;
                StartCoroutine(ThrowFireball());
                return;
            }

            if (coneReady)
            {
                basicStreak++;
                StartCoroutine(ConeFire());
                return;
            }

            // Không khạc được (Player ngoài tầm): ném cầu lửa để giữ áp lực.
            if (throwReady)
            {
                basicStreak = 0;
                StartCoroutine(ThrowFireball());
                return;
            }

            // Chưa tới nơi thì phải phát Walk cho khớp chuyển động.
            Play(stillWalking ? WalkState : IdleState);
        }

        // ---- Chiêu 1: phun lửa hình nón ----
        private IEnumerator ConeFire()
        {
            busy = true;
            nextCone = Time.time + coneCooldown;
            SetMovement(false);
            Play(ConeState);

            // Bật tia lửa NGAY khi bắt đầu khạc, cùng lúc với animation, để không
            // thấy cảnh "khạc tia nhỏ trước, tia lớn hiện sau".
            Vector2 toPlayer = player != null
                ? (Vector2)player.position - (Vector2)transform.position
                : (Vector2)transform.right;

            const float ConeSpriteWidth = 2.34f;
            float coneScale = coneLength / ConeSpriteWidth;
            FireConeVfx fire = ShowConeVfx(toPlayer, coneScale);

            yield return new WaitForSeconds(0.6f);

            if (player == null) { SetMovement(true); busy = false; currentState = 0; yield break; }

            // Kiểm ngay trên luồng lửa đã vẽ, không dùng bán kính quanh Golem.
            if (playerHealth != null && fire != null && fire.ContainsPoint(player.position))
            {
                playerHealth.TakeCombatDamage(coneDamage, transform.position);
            }

            yield return new WaitForSeconds(0.4f);
            SetMovement(true);
            busy = false;
            currentState = 0;
        }

        // ---- Chiêu 2: hồi máu ----
        private IEnumerator Heal()
        {
            busy = true;
            healedThisLife = true;
            nextHeal = Time.time + healCooldown;
            SetMovement(false);
            Play(HealState);
            ShowVfxAt(transform.position, healVfx, 1f);

            yield return new WaitForSeconds(0.8f);

            int amount = Mathf.RoundToInt(health.MaxHealth * healAmount);
            health.HealBy(amount);

            yield return new WaitForSeconds(0.4f);
            SetMovement(true);
            busy = false;
            currentState = 0;
        }

        // ---- Chiêu 3: ném cầu lửa ----
        private IEnumerator ThrowFireball()
        {
            busy = true;
            nextThrow = Time.time + throwCooldown;
            SetMovement(false);
            Play(ThrowState);

            yield return new WaitForSeconds(0.5f);

            if (player != null)
            {
                float facing = view != null && view.flipX ? -1f : 1f;
                Vector3 hand = transform.TransformPoint(new Vector3(
                    throwHandOffset.x * facing, throwHandOffset.y, 0f));
                ShowVfxAt(hand, fireballVfx, 0.6f);

                var go = new GameObject("GolemFireball");
                go.transform.SetParent(transform.parent, true);
                go.transform.position = hand;

                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = fireballVfx;
                sr.sortingOrder = 20;

                var ball = go.AddComponent<GolemFireball>();
                ball.Launch(player.position, smallBallSprite, lavaPoolSprite);
            }

            yield return new WaitForSeconds(0.5f);
            SetMovement(true);
            busy = false;
            currentState = 0;
        }

        private void SetMovement(bool on)
        {
            if (movement != null) movement.enabled = on;
        }

        private void Play(int state)
        {
            if (currentState == state) return;
            currentState = state;
            if (animator != null) animator.Play(state, 0, 0f);
        }

        /// <summary>
        /// Hiện hiệu ứng tại một điểm trong WORLD space (không làm con của Golem).
        ///
        /// Không parent vào Golem vì Golem có scale 2: mọi localPosition/localScale
        /// đều bị nhân đôi, phải chia lại và rất dễ lệch. Hiệu ứng chỉ sống 0,6s
        /// trong lúc Golem đứng yên nên không cần bám theo.
        ///
        /// Sprite nón có pivot ở ĐUÔI (mép trái, alignment LeftCenter), nên đặt
        /// gốc sprite tại miệng là đuôi tự dính vào miệng, đầu nón toả ra trước.
        /// </summary>
        private void ShowVfxAt(Vector3 worldPosition, Sprite sprite, float scale,
                               Vector2 aimDirection = default)
        {
            if (sprite == null) return;

            var go = new GameObject("VFX_" + sprite.name);
            go.transform.SetParent(transform.parent, true);
            go.transform.position = worldPosition;
            go.transform.localScale = Vector3.one * scale;

            if (aimDirection.sqrMagnitude > 0.0001f)
            {
                float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
                go.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            }

            // Nở ra + mờ dần thay vì bật/tắt tĩnh.
            go.AddComponent<BurstVfx>().Setup(sprite, vfxDuration, growTo: 1.3f);
        }

        /// <summary>
        /// Tia lửa khạc ra: đuôi tia đặt đúng tại miệng Golem, xoay về phía Player.
        ///
        /// KHÔNG đoán pivot: đọc thẳng sprite.pivot rồi tính điểm đuôi trong local
        /// space, sau đó dịch object để điểm đó rơi đúng vào miệng.
        ///
        /// mouthOffset là toạ độ LOCAL của Golem (trước khi nhân scale 2), nên phải
        /// nhân với lossyScale để ra unit thật trên màn hình.
        /// </summary>
        private FireConeVfx ShowConeVfx(Vector2 toPlayer, float scale)
        {
            if (coneVfx == null) return null;

            Vector2 dir = toPlayer.sqrMagnitude > 0.0001f
                ? toPlayer.normalized
                : (Vector2)transform.right;

            // Miệng trong world. localScale của Golem là 2 nên mouthOffset (local)
            // phải nhân lên, nếu không tia nằm thấp hơn miệng thật.
            float golemScale = Mathf.Abs(transform.lossyScale.x);
            if (golemScale < 0.0001f) golemScale = 1f;

            Vector3 mouth = transform.position
                            + (Vector3)(dir * (mouthOffset.x * golemScale))
                            + Vector3.up * (mouthOffset.y * golemScale);

            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            // Lưới lửa tự đặt mép trái giữa ở miệng, không phụ thuộc pivot import.
            var vfx = new GameObject("VFX_Cone");
            vfx.transform.SetParent(transform.parent, true);
            var fire = vfx.AddComponent<FireConeVfx>();
            fire.Setup(coneVfx, vfxDuration, mouth,
                Quaternion.Euler(0f, 0f, angle), scale);
            return fire;
        }

        // Vị trí miệng trong world space.
        //
        // LƯU Ý: sprite Golem có pivot ở CHÂN (y=0) chứ không phải tâm, nên
        // transform.position là mặt đất dưới chân. Vì vậy Y phải là chiều cao
        // thật từ đất lên miệng (~2,9 unit với scale 2), không phải "lệch so với tâm".
        private Vector3 MouthPosition(Vector2 toPlayer)
        {
            Vector2 facing = toPlayer.sqrMagnitude > 0.0001f
                ? toPlayer.normalized
                : (Vector2)transform.right;

            return transform.position
                   + (Vector3)(facing * mouthOffset.x)
                   + Vector3.up * mouthOffset.y;
        }
    }
}
