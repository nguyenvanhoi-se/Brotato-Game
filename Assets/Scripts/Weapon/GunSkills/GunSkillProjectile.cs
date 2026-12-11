using System.Collections.Generic;
using UnityEngine;

public enum GunSkill { None, Ricochet, Piercing, DeathScatter }
public enum GunBranch { Basic, Spread, Burst, Piercing }

internal struct GunShotEffects
{
    public GunLevel11.Volley Volley;
    public GunCoreTwo.Volley CoreVolley;
    public bool Plasma;
    public bool Piercing;
    public float PiercingDamageFraction;
    public int Ricochets;
    public int ImpactAudio;
    public float Knockback;
    public int BlastDamage;
    public float BlastRadius;
    public float SlowFraction;
}

[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public sealed class GunSkillProjectile : MonoBehaviour
{
    private readonly HashSet<int> hitEnemies = new HashSet<int>();
    private GunSkillWeapon weapon;
    private Rigidbody2D body;
    private SpriteRenderer artwork;
    private Sprite[] tracerFrames;
    private GunCoreTwo coreTwo;
    private bool crossedPortal;
    private EnemyHealth ricochetTarget;
    private Vector2 direction;
    private GunShotEffects effects;
    private int remainingRicochets;
    private bool consumed;
    private int damage;
    private float flightTime;

    internal void Launch(GunSkillWeapon owner, Vector2 heading, int hitDamage,
        GunShotEffects effectsOnHit, GunCoreTwo core, SpriteRenderer visual, Sprite[] tracer)
    {
        weapon = owner;
        body = GetComponent<Rigidbody2D>();
        direction = heading;
        effects = effectsOnHit;
        remainingRicochets = effects.Ricochets;
        damage = hitDamage;
        coreTwo = core;
        artwork = visual;
        tracerFrames = tracer;
        Destroy(gameObject, 2.5f);
    }

    private void Update()
    {
        if (tracerFrames == null) return;
        flightTime += Time.deltaTime;
        artwork.sprite = tracerFrames[Mathf.FloorToInt(flightTime * 30f) % tracerFrames.Length];
    }

    private void FixedUpdate()
    {
        if (ricochetTarget != null && ricochetTarget.CurrentHealth > 0)
        {
            Vector2 toTarget = (Vector2)ricochetTarget.transform.position - body.position;
            if (toTarget.sqrMagnitude > 0.001f)
                direction = toTarget.normalized;
        }

        Vector2 next = body.position + direction * (10f * Time.fixedDeltaTime);
        if (effects.Piercing && !crossedPortal && coreTwo != null &&
            coreTwo.CrossPortal(effects.CoreVolley, body.position, next, direction, out Vector2 exit, out Vector2 back))
        {
            crossedPortal = true;
            body.position = exit;
            direction = back;
            ricochetTarget = null;
            body.rotation = Vector2.SignedAngle(Vector2.right, direction);
            return;
        }
        body.MoveRotation(Vector2.SignedAngle(Vector2.right, direction));
        body.MovePosition(next);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (consumed) return;

        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();
        if (enemy == null || enemy.CurrentHealth <= 0)
            return;
        // A piercing shot can hit another enemy on the way to its selected bounce target.
        bool passingEnemy = ricochetTarget != null && ricochetTarget.CurrentHealth > 0 && enemy != ricochetTarget;
        if (passingEnemy && !effects.Piercing) return;
        if (!hitEnemies.Add(enemy.GetInstanceID()))
            return;

        if (!passingEnemy) ricochetTarget = null;
        Vector2 impact = enemy.transform.position;
        float damageFraction = effects.Piercing && hitEnemies.Count > 1 ? effects.PiercingDamageFraction : 1f;
        weapon.ApplyDamage(enemy, damage, damageFraction);
        int impactCue = effects.Piercing ? 25 : effects.ImpactAudio;
        if (impactCue != 0) GameplayAudio.Play(this, impactCue, GameplayAudio.Phase.Hit, .78f);
        if (effects.Volley != null) weapon.RegisterHit(effects.Volley, enemy);
        if (effects.CoreVolley != null) coreTwo.Hit(effects.CoreVolley, enemy, direction, crossedPortal);
        if (effects.Plasma) coreTwo.ApplyPoison(effects.CoreVolley, enemy);

        if (enemy.CurrentHealth > 0 && (effects.Knockback > 0f || effects.SlowFraction > 0f) &&
            enemy.TryGetComponent<GunSkillTargetEffects>(out var targetEffects))
        {
            if (effects.Knockback > 0f) targetEffects.Push(direction * effects.Knockback);
            if (effects.SlowFraction > 0f) targetEffects.ApplySlow(effects.SlowFraction);
        }

        if (effects.BlastDamage > 0)
            weapon.RocketBlast(impact, effects.BlastRadius, effects.BlastDamage, enemy);

        if (!passingEnemy && remainingRicochets > 0)
        {
            ricochetTarget = FindNearestEnemy(impact);
            if (ricochetTarget != null)
            {
                remainingRicochets--;
                GameplayAudio.Play(this, 24, GameplayAudio.Phase.Travel);
                Vector2 toTarget = (Vector2)ricochetTarget.transform.position - body.position;
                if (toTarget.sqrMagnitude > 0.001f)
                    direction = toTarget.normalized;
                weapon.ShowImpact(impact, new Color(0.55f, 1f, 0.55f));
                return;
            }
        }

        if (effects.Piercing)
        {
            weapon.ShowImpact(impact, new Color(0.45f, 0.85f, 1f));
            return;
        }

        consumed = true;
        gameObject.SetActive(false);
        Destroy(gameObject);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        // A new ricochet target may already overlap this projectile.
        if (ricochetTarget != null) OnTriggerEnter2D(other);
    }

    private EnemyHealth FindNearestEnemy(Vector2 impact)
    {
        EnemyHealth nearest = null;
        float nearestDistance = float.PositiveInfinity;
        foreach (EnemyHealth enemy in FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
        {
            if (enemy.CurrentHealth <= 0 || hitEnemies.Contains(enemy.GetInstanceID())) continue;
            float distance = ((Vector2)enemy.transform.position - impact).sqrMagnitude;
            if (distance >= nearestDistance) continue;
            nearest = enemy;
            nearestDistance = distance;
        }
        return nearest;
    }
}
