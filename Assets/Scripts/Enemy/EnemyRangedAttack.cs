using System.Collections;
using UnityEngine;

/// <summary>
/// Cung thủ: đứng trong khoảng cách bắn thì bắn mũi tên về phía Player.
/// Mỗi phát có thời gian giơ cung rồi mới bắn ra đạn, nên người chơi thấy trước và né được.
/// </summary>
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(EnemyHealth))]
public class EnemyRangedAttack : MonoBehaviour
{
    [Header("Bắn")]
    [Tooltip("Chỉ bắn khi Player trong tầm này.")]
    [SerializeField, Min(1f)] private float fireRange = 6f;
    [Tooltip("Giơ cung bao lâu rồi mới bắn ra đạn.")]
    [SerializeField, Min(0f)] private float windupTime = 0.3f;
    [Tooltip("Khoảng cách giữa hai phát bắn.")]
    [SerializeField, Min(0.1f)] private float cooldown = 1f;
    [SerializeField, Min(1)] private int damage = 8;

    [Header("Đạn")]
    [SerializeField] private EnemyProjectile projectilePrefab;
    [SerializeField, Min(0f)] private float spawnOffset = 0.6f;

    private Animator animator;
    private EnemyHealth health;
    private SpriteRenderer view;
    private Transform player;
    private float nextFireTime;
    private bool firing;
    private int currentState;

    public int Damage { get => damage; set => damage = Mathf.Max(1, value); }

    public void SetPlayerActor(Transform target) => player = target;

    private static readonly int IdleState = Animator.StringToHash("Idle");
    private static readonly int WalkState = Animator.StringToHash("Walk");
    private static readonly int AttackState = Animator.StringToHash("Attack");

    private void Awake()
    {
        animator = GetComponent<Animator>();
        health = GetComponent<EnemyHealth>();
        view = GetComponentInChildren<SpriteRenderer>();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    private bool StunnedInLiveRun => TryGetComponent<GunSkillTargetEffects>(out var status) &&
        status.LiveRun && status.IsStunned;

    private void Update()
    {
        if (firing || health == null || health.CurrentHealth <= 0 || StunnedInLiveRun)
        {
            return;
        }

        if (player == null)
        {
            PlayState(IdleState);
            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);

        // Chưa vào tầm thì để animation đi bộ, EnemyRangedMovement lo việc tiến lại.
        if (distance > fireRange)
        {
            PlayState(WalkState);
            return;
        }

        PlayState(IdleState);
        if (Time.time >= nextFireTime)
        {
            StartCoroutine(Fire());
        }
    }

    // Chỉ gọi Play khi đổi state, gọi mỗi frame sẽ reset animation về frame 0.
    private void PlayState(int state)
    {
        if (currentState == state)
        {
            return;
        }
        currentState = state;
        animator.Play(state, 0, 0f);
    }

    private IEnumerator Fire()
    {
        firing = true;
        nextFireTime = Time.time + cooldown + windupTime;
        PlayState(AttackState);

        yield return new WaitForSeconds(windupTime);

        // Player có thể đã chết hoặc chạy khỏi tầm trong lúc giơ cung.
        if (player != null && health != null && health.CurrentHealth > 0 && !StunnedInLiveRun)
        {
            Vector2 toPlayer = (Vector2)player.position - (Vector2)transform.position;
            if (toPlayer.magnitude <= fireRange)
            {
                SpawnProjectile(toPlayer.normalized, toPlayer);
            }
        }

        firing = false;
        currentState = 0;
    }

    private void SpawnProjectile(Vector2 direction, Vector2 toPlayer)
    {
        if (projectilePrefab == null)
        {
            Debug.LogWarning("EnemyRangedAttack: chưa gắn đạn (Enemy Projectile Prefab) trong Inspector.", this);
            return;
        }

        Vector3 spawnPosition = transform.position
            + (Vector3)(direction * Mathf.Max(0f, spawnOffset));
        EnemyProjectile projectile = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);
        projectile.SetDirection(direction);
        projectile.SetDamage(damage);
        GameplayAudio.Play(this, 112);
        if (TryGetComponent<MageEnemyStatus>(out var status))
            projectile.ScaleDamage(status.OutgoingDamageMultiplier);

        if (view != null)
        {
            view.flipX = toPlayer.x < 0f;
        }
    }
}
