using UnityEngine.SceneManagement;

// Test tuning is isolated to the balancing scenes. Other scenes retain the
// existing gameplay values.
public static class CombatBalanceTrialSettings
{
    public static bool Proposed { get; set; }
    public static bool Intermediate { get; set; }

    private static bool IsBalancingTest => SceneManager.GetActiveScene().name == "BalancingTest";
    private static bool IsProposed => IsBalancingTest || (Proposed &&
        SceneManager.GetActiveScene().name == "CombatBalanceTest");
    private static bool IsIntermediate => !IsBalancingTest && Intermediate &&
        SceneManager.GetActiveScene().name == "CombatBalanceTest";

    public static float HealthPerStatLevel => IsIntermediate ? .075f : IsProposed ? .05f : GameplayProgressionRules.HealthPerStatLevel;
    public static float MovementPerStatLevel => IsIntermediate ? .0175f : IsProposed ? .01f : GameplayProgressionRules.MovementPerStatLevel;
    public static float DamagePerStatLevel => IsIntermediate ? .075f : IsProposed ? .05f : GameplayProgressionRules.DamagePerStatLevel;
    public static float MeleeBasicDamage => IsProposed ? 9f : 7f;
    public static float MageFireDamage => IsProposed ? 16f : 20f;
}
