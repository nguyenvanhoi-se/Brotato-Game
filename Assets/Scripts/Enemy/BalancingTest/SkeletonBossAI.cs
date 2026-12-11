using System.Collections;
using UnityEngine;

namespace BalancingTestEnemies
{
    /// <summary>
    /// Trùm Xương khô cầm kiếm (map 2, 2 mạng). Ba chiêu:
    ///
    ///   1. Lướt tới áp sát      — hồi 3s  (ĐÒN THƯỜNG, dùng nhiều nhất)
    ///   2. Xoay kiếm vòng tròn  — hồi 10s
    ///   3. Nhảy tới rồi gầm     — hồi 14s
    ///
    /// Giữ chém cận chiến có sẵn; lướt là chiêu chủ lực trong ba chiêu.
    /// Xoay kiếm và gầm chỉ dùng khi đã hồi.
    /// </summary>
    [RequireComponent(typeof(EnemyHealth))]
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(Rigidbody2D))]
    public class SkeletonBossAI : MonoBehaviour
    {
        [Header("Tầm")]
        [Tooltip("Xa hơn mức này thì mới dùng chiêu lướt/nhảy.")]
        [SerializeField, Min(0.5f)] private float approachRange = 4f;
        [Tooltip("Bán kính chiêu xoay kiếm.")]
        [SerializeField, Min(0.5f)] private float spinRadius = 2.2f;
        [Tooltip("Bán kính sóng gầm.")]
        [SerializeField, Min(0.5f)] private float roarRadius = 3f;

        [Header("Sát thương")]
        [SerializeField, Min(1)] private int dashDamage = 20;
        [SerializeField, Min(1)] private int spinDamage = 30;
        [SerializeField, Min(1)] private int roarDamage = 35;

        [Header("Hồi chiêu (giây)")]
        [SerializeField, Min(0.1f)] private float dashCooldown = 8f;
        [SerializeField, Min(0.1f)] private float spinCooldown = 10f;
        [SerializeField, Min(0.1f)] private float roarCooldown = 14f;

        [Header("Chuyển động")]
        [Tooltip("Tốc độ lướt, unit/giây.")]
        [SerializeField, Min(1f)] private float dashSpeed = 10f;
        [Tooltip("Thời gian lướt.")]
        [SerializeField, Min(0.05f)] private float dashDuration = 0.25f;

        [Header("Hiệu ứng (VFX)")]
        [SerializeField] private Sprite spinVfx;
        [SerializeField] private Sprite roarVfx;
        [SerializeField] private Sprite dashVfx;
        [Tooltip("Bao lâu thì tắt hiệu ứng sau khi hiện.")]
        [SerializeField, Min(0.05f)] private float vfxDuration = 0.5f;

        private EnemyHealth health;
        private Animator animator;
        private Rigidbody2D body;
        private SpriteRenderer view;
        private EnemyController movement;

        private Transform player;
        private PlayerHealth playerHealth;

        private float nextDash;
        private float nextSpin;
        private float nextRoar;
        private bool busy;
        private int basicStreak;

        private float nextMelee;

        [Header("Chém cận chiến")]
        [SerializeField, Min(0.5f)] private float meleeRange = 1.4f;
        [SerializeField, Min(1)] private int meleeDamage = 25;
        [SerializeField, Min(0.2f)] private float meleeCooldown = 1.6f;
        private static readonly int AttackState = Animator.StringToHash("Attack");

        private static readonly int IdleState = Animator.StringToHash("Idle");
        private static readonly int WalkState = Animator.StringToHash("Walk");
        private static readonly int DashState = Animator.StringToHash("Dash");
        private static readonly int SpinState = Animator.StringToHash("SpinSlash");
        private static readonly int JumpState = Animator.StringToHash("Jump");
        private static readonly int RoarState = Animator.StringToHash("Roar");

        private int currentState;

        private void Awake()
        {
            health = GetComponent<EnemyHealth>();
            animator = GetComponent<Animator>();
            body = GetComponent<Rigidbody2D>();
            view = GetComponentInChildren<SpriteRenderer>();
            movement = GetComponent<EnemyController>();

            // Không dùng EnemyMeleeAttack: nó ghi đè animation mỗi frame và giết
            // animation chiêu của trùm. Boss tự điều phối chém cận chiến và các chiêu.
            EnemyMeleeAttack oldMelee = GetComponent<EnemyMeleeAttack>();
            if (oldMelee != null) oldMelee.enabled = false;

            PlayerHealth found = FindFirstObjectByType<PlayerHealth>();
            GameObject playerObject = found != null ? found.gameObject : null;
            if (playerObject != null)
            {
                player = playerObject.transform;
                playerHealth = playerObject.GetComponent<PlayerHealth>();
            }

            if (movement != null) movement.SetStopDistance(meleeRange);

            // Mất 1 mạng: reset hồi chiêu để mạng sau đánh ngay, không phải chờ.
            health.LifeLost += OnLifeLost;
        }

        private void OnDestroy()
        {
            if (health != null) health.LifeLost -= OnLifeLost;
        }

        private void OnLifeLost(int livesLeft)
        {
            nextDash = 0f;
            nextSpin = 0f;
            nextRoar = 0f;
            nextMelee = 0f;
            basicStreak = 0;
        }

        private void Update()
        {
            if (player == null || health == null || health.CurrentHealth <= 0)
            {
                return;
            }

            if (view != null)
            {
                view.flipX = player.position.x < transform.position.x;
            }

            if (busy)
            {
                return;
            }

            float distance = Vector2.Distance(transform.position, player.position);

            // Ở xa: chạy đuổi giữa các lần lướt, không chặn Dash theo approachRange.
            if (distance > approachRange)
            {
                if (Time.time >= nextDash)
                {
                    basicStreak++;
                    StartCoroutine(Dash());
                }
                else Play(WalkState);
                return;
            }

            // Chọn chiêu. Đòn thường (lướt) phải xuất hiện nhiều nhất, nên dùng
            // 2 lần liền rồi mới nhường 1 lượt cho chiêu phụ đã hồi.
            bool spinReady = distance <= spinRadius && Time.time >= nextSpin;
            bool roarReady = Time.time >= nextRoar;

            if (basicStreak >= 2 && (roarReady || spinReady))
            {
                basicStreak = 0;
                if (roarReady) { StartCoroutine(Roar()); return; }
                StartCoroutine(SpinSlash());
                return;
            }

            if (Time.time >= nextDash)
            {
                basicStreak++;
                StartCoroutine(Dash());
                return;
            }

            // Đòn thường đang hồi: dùng chiêu phụ để không đứng không.
            if (roarReady) { basicStreak = 0; StartCoroutine(Roar()); return; }
            if (spinReady) { basicStreak = 0; StartCoroutine(SpinSlash()); return; }

            if (distance <= meleeRange)
            {
                if (Time.time >= nextMelee) StartCoroutine(MeleeAttack());
                else Play(IdleState);
                return;
            }
            Play(WalkState);
        }

        private IEnumerator MeleeAttack()
        {
            busy = true;
            nextMelee = Time.time + meleeCooldown;
            Play(AttackState);
            yield return new WaitForSeconds(0.35f);
            if (player != null && playerHealth != null &&
                Vector2.Distance(transform.position, player.position) <= meleeRange)
                playerHealth.TakeCombatDamage(meleeDamage, transform.position);
            yield return new WaitForSeconds(0.2f);
            busy = false;
            currentState = 0;
        }

        // ---- Chiêu 1: lướt tới áp sát (đòn thường, dùng nhiều nhất) ----
        private IEnumerator Dash()
        {
            busy = true;
            nextDash = Time.time + dashCooldown;
            SetMovement(false);
            Play(DashState);
            ShowVfx(dashVfx, 1f);

            Vector2 direction = ((Vector2)player.position - body.position).normalized;
            float elapsed = 0f;

            while (elapsed < dashDuration)
            {
                body.MovePosition(BalancingMapBoundary.ClampIfBound(body, body.position + direction * (dashSpeed * Time.fixedDeltaTime)));

                // Trúng Player trong lúc lướt thì gây sát thương một lần.
                if (playerHealth != null &&
                    Vector2.Distance(body.position, player.position) <= 1.3f)
                {
                    playerHealth.TakeCombatDamage(dashDamage, transform.position);
                    break;
                }

                elapsed += Time.fixedDeltaTime;
                yield return new WaitForFixedUpdate();
            }

            // Chỉ nối xoay nếu lướt đã đưa boss vào tầm; còn xa thì tiếp tục đuổi.
            // Chiêu xoay trong combo không phải chờ cooldown của lần xoay trước.
            if (player != null && health != null && health.CurrentHealth > 0 &&
                Vector2.Distance(body.position, player.position) <= spinRadius)
            {
                yield return SpinSlash();
                yield break;
            }
            SetMovement(true);
            busy = false;
        }

        // ---- Chiêu 2: xoay kiếm vòng tròn ----
        private IEnumerator SpinSlash()
        {
            busy = true;
            nextSpin = Time.time + spinCooldown;
            SetMovement(false);
            Play(SpinState);

            yield return new WaitForSeconds(0.45f);
            ShowVfx(spinVfx, spinRadius * 0.85f);

            if (player != null && playerHealth != null &&
                Vector2.Distance(transform.position, player.position) <= spinRadius)
            {
                playerHealth.TakeCombatDamage(spinDamage, transform.position);
            }

            yield return new WaitForSeconds(0.35f);

            SetMovement(true);
            busy = false;
        }

        // ---- Chiêu 3: nhảy tới rồi gầm ----
        private IEnumerator Roar()
        {
            busy = true;
            nextRoar = Time.time + roarCooldown;
            SetMovement(false);

            // Nhảy: nhích về phía Player rồi gầm.
            Play(JumpState);
            Vector2 from = body.position;
            Vector2 to = Vector2.MoveTowards(from, player.position, 2.5f);

            float t = 0f;
            while (t < 0.45f)
            {
                t += Time.deltaTime;
                body.MovePosition(BalancingMapBoundary.ClampIfBound(body, Vector2.Lerp(from, to, t / 0.45f)));
                yield return null;
            }

            Play(RoarState);
            yield return new WaitForSeconds(0.3f);
            ShowVfx(roarVfx, roarRadius * 0.75f);

            // Sóng gầm: trúng nếu Player còn trong bán kính.
            if (player != null && playerHealth != null &&
                Vector2.Distance(transform.position, player.position) <= roarRadius)
            {
                playerHealth.TakeCombatDamage(roarDamage, transform.position);
            }

            yield return new WaitForSeconds(0.5f);

            SetMovement(true);
            busy = false;
        }

        private void SetMovement(bool on)
        {
            if (movement != null) movement.enabled = on;
        }

        // Hiện hiệu ứng tại vị trí trùm. Tạo object con nên đi theo trùm nếu nó
        // di chuyển, và tự mất khi trùm chết. Nở ra + mờ dần cho mượt.
        private void ShowVfx(Sprite sprite, float scale = 1f)
        {
            if (sprite == null) return;

            var go = new GameObject("VFX_" + sprite.name);
            go.transform.SetParent(transform, false);
            go.transform.localPosition = Vector3.zero;
            go.transform.localScale = Vector3.one * scale;

            go.AddComponent<BurstVfx>().Setup(sprite, vfxDuration, growTo: 1.35f);
        }

        // Chỉ gọi Play khi đổi state, gọi mỗi frame sẽ reset animation về frame 0.
        private void Play(int state)
        {
            if (currentState == state) return;
            currentState = state;
            if (animator != null) animator.Play(state, 0, 0f);
        }
    }
}
