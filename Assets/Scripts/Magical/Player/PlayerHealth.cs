using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private float damageCooldown = 0.75f;

    [SerializeField] private int currentHealth;

    private float nextDamageTime;
    private float combatSlowUntil, combatFreezeUntil, minigameSlowUntil;
    private float combatSlow = 1f;

    internal float TerrainMoveMultiplier { get; set; } = 1f;

    internal float CombatMoveMultiplier => Time.time < combatFreezeUntil ? 0f
        : Mathf.Min(TerrainMoveMultiplier, Mathf.Min(Time.time < combatSlowUntil ? combatSlow : 1f,
            Time.time < minigameSlowUntil ? .1f : 1f));

    internal void ApplyMinigamePenalty() => minigameSlowUntil = Time.time + 3f;

    internal void ApplyCombatSlow(float multiplier, float duration)
    {
        combatSlow = Mathf.Min(Time.time < combatSlowUntil ? combatSlow : 1f, Mathf.Clamp01(multiplier));
        combatSlowUntil = Mathf.Max(combatSlowUntil, Time.time + duration);
    }

    internal void FreezeCombatMovement(float duration) =>
        combatFreezeUntil = Mathf.Max(combatFreezeUntil, Time.time + duration);
    private bool isDead;
    private bool canTakeDamage = true;
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public event Action Died;
    internal Func<Vector2, int, int> ModifyCombatDamage { get; set; }

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage) => ApplyDamage(damage, null);

    internal void TakeCombatDamage(int damage, Vector2 source) => ApplyDamage(damage, source);

    private void ApplyDamage(int damage, Vector2? source)
    {
        if (!canTakeDamage || isDead || damage <= 0)
        {
            return;
        }

        if (Time.time < nextDamageTime)
        {
            return;
        }

        if (source.HasValue && ModifyCombatDamage != null)
            damage = ModifyCombatDamage(source.Value, damage);
        if (damage <= 0) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);
        GameplayAudio.Play(this, 4);
        nextDamageTime = Time.time + Mathf.Max(0f, damageCooldown);

        Debug.Log($"Player HP: {currentHealth}/{maxHealth}");

        if (currentHealth == 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;

        Debug.Log("Player đã chết!");
        Died?.Invoke();
    }

    public void SetDamageEnabled(bool value)
    {
        canTakeDamage = value;
    }

    public void IncreaseMaximumHealthAndHeal(int amount)
    {
        if (amount <= 0 || isDead) return;
        maxHealth += amount;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
    }

    // Sang map mới thì hồi đầy máu.
    public void RestoreFullHealth()
    {
        currentHealth = maxHealth;
        isDead = false;
        canTakeDamage = true;
        nextDamageTime = 0f;
        combatSlowUntil = combatFreezeUntil = minigameSlowUntil = 0f;
        combatSlow = 1f;
        TerrainMoveMultiplier = 1f;
    }

    public bool Heal(int amount)
    {
        if (isDead || amount <= 0 || currentHealth >= maxHealth) return false;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        return true;
    }
}
