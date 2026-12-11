using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 30;
    [Tooltip("-1: tính EXP theo HP. 0: không cho EXP. Số dương: EXP riêng của prefab.")]
    [SerializeField, Min(-1)] private int experienceReward = -1;

    [Header("Chết")]
    [SerializeField, Min(0f)] private float deathDelay = 1.2f;

    [SerializeField, Min(1)] private int maxLives = 1;
    private int currentLives;
    private int currentHealth;
    internal event Action<int> LifeLost;

    internal void HealBy(int amount)
    {
        if (amount > 0 && currentHealth > 0)
            currentHealth += Mathf.Min(amount, maxHealth - currentHealth);
    }
    private bool dying;
    private Animator animator;
    private Collider2D hitbox;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    internal bool IsElite { get; set; }
    internal int TotalEncounterHealth => maxHealth * Mathf.Max(1, maxLives);
    internal int RemainingEncounterHealth => currentHealth > 0 ? currentHealth + (currentLives - 1) * maxHealth : 0;
    public int ExperienceReward => experienceReward;
    public event Action<EnemyHealth> Died;
    internal static event Action<EnemyHealth, int, bool> DamageApplied;
    internal static event Action<EnemyHealth> Defeated;

    private static readonly int DeathState = Animator.StringToHash("Death");

    private void Awake()
    {
        currentHealth = maxHealth;
        currentLives = Mathf.Max(1, maxLives);
        animator = GetComponent<Animator>();
        hitbox = GetComponent<Collider2D>();
    }

    public void TakeDamage(int damage) => TakeDamage(damage, false);

    internal void TakeDamage(int damage, bool critical)
    {
        if (dying || currentHealth <= 0 || damage <= 0)
        {
            return;
        }

        int lostHealth = Mathf.Min(currentHealth, damage);
        currentHealth -= lostHealth;
        DamageApplied?.Invoke(this, lostHealth, critical);

        if (currentHealth <= 0)
        {
            if (currentLives > 1)
            {
                currentLives--;
                currentHealth = maxHealth;
                LifeLost?.Invoke(currentLives);
            }
            else Die();
        }
    }

    internal void ApplyMinigameDamage()
    {
        int remaining = Mathf.CeilToInt(TotalEncounterHealth * .25f);
        while (remaining > 0 && !dying && currentHealth > 0)
        {
            int damage = Mathf.Min(remaining, currentHealth);
            TakeDamage(damage);
            remaining -= damage;
        }
    }

    public void InitializeHealth(int health)
    {
        maxHealth = Mathf.Max(1, health);
        currentHealth = maxHealth;
    }

    public void InitializeHealth(int health, int reward)
    {
        InitializeHealth(health);
        if (reward >= 0) experienceReward = reward;
    }

    // Dùng cho EnemyGrowth: nâng máu tối đa và cộng phần chênh vào máu hiện tại,
    // để quái đang bị thương không tự hồi đầy khi mạnh lên.
    public void GrowHealth(int newMaxHealth)
    {
        int target = Mathf.Max(1, newMaxHealth);
        int gain = target - maxHealth;
        maxHealth = target;
        currentHealth = Mathf.Clamp(currentHealth + Mathf.Max(0, gain), 0, maxHealth);
    }

    // Chạy animation chết rồi mới xoá, để người chơi thấy quái ngã xuống.
    private void Die()
    {
        dying = true;

        foreach (MonoBehaviour behaviour in GetComponents<MonoBehaviour>())
        {
            if (behaviour == null || behaviour == this || behaviour == animator) continue;
            behaviour.StopAllCoroutines();
            behaviour.enabled = false;
        }
        if (hitbox != null) hitbox.enabled = false;
        if (animator != null) animator.Play(DeathState, 0, 0f);

        Died?.Invoke(this);
        Defeated?.Invoke(this);
        GameplayAudio.Play(this, 110, GameplayAudio.Phase.End);
        Destroy(gameObject, deathDelay);
    }
}
