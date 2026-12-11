using System.Collections;
using UnityEngine;

internal sealed class GunLabBoss : MonoBehaviour
{
    private Rigidbody2D bossBody;
    private Transform player;
    private System.Func<bool> playerStanding;
    private System.Action<Vector2, int> receiveAttack;
    private Vector2 arenaOffset;
    private EnemyController movement;
    private EnemyHealth health;
    private GunSkillTargetEffects targetEffects;
    private bool CanAttack => PlayerStanding && (targetEffects == null || !targetEffects.IsStunned);
    private bool PlayerStanding => player != null && health != null && health.CurrentHealth > 0 && playerStanding();
    private Sprite projectile;
    private Material material;

    internal void Setup(Transform target, Sprite shot, Material spriteMaterial,
        System.Func<bool> targetAlive, System.Action<Vector2, int> onHit, Vector2 offset)
    {
        player = target;
        playerStanding = targetAlive;
        receiveAttack = onHit;
        arenaOffset = offset;
        projectile = shot;
        material = spriteMaterial;
        bossBody = GetComponent<Rigidbody2D>();
        movement = GetComponent<EnemyController>();
        health = GetComponent<EnemyHealth>();
        targetEffects = GetComponent<GunSkillTargetEffects>();
        StartCoroutine(Attack());
    }

    private IEnumerator Attack()
    {
        yield return new WaitForSeconds(1.45f);
        while (true)
        {
            if (!CanAttack)
            {
                yield return null;
                continue;
            }
            yield return Fan();
            yield return new WaitForSeconds(0.75f);
            if (CanAttack) yield return Dash();
            yield return new WaitForSeconds(0.85f);
        }
    }

    private IEnumerator Fan()
    {
        Vector2 origin = bossBody.position;
        Vector2 aim = ((Vector2)player.position - origin).normalized;
        var mark = Telegraph(origin, origin + aim * 7f, 0.13f);
        GameplayAudio.Play(this, 115, GameplayAudio.Phase.Windup);
        yield return new WaitForSeconds(0.62f);
        Destroy(mark.gameObject);
        if (!CanAttack) yield break;
        GameplayAudio.Play(this, 115);
        for (int i = 0; i < 5; i++)
        {
            Vector2 heading = Quaternion.Euler(0, 0, (i - 2) * 13f) * aim;
            StartCoroutine(Orb(origin, heading));
        }
    }

    private IEnumerator Orb(Vector2 origin, Vector2 heading)
    {
        var obj = new GameObject("Boss fan projectile");
        obj.transform.SetParent(transform);
        obj.transform.position = origin;
        obj.transform.rotation = Quaternion.Euler(0f, 0f, Vector2.SignedAngle(Vector2.right, heading));
        var sprite = obj.AddComponent<SpriteRenderer>();
        sprite.sprite = projectile;
        sprite.sharedMaterial = material;
        sprite.color = new Color(1f, 0.34f, 0.17f);
        sprite.sortingOrder = 6;
        obj.transform.localScale = new Vector3(0.44f / projectile.bounds.size.x, 0.23f / projectile.bounds.size.y, 1f);
        Vector2 previous = origin;
        for (float elapsed = 0f; elapsed < 1.75f; elapsed += Time.deltaTime)
        {
            Vector2 next = origin + heading * (7.5f * elapsed);
            obj.transform.position = next;
            if (PlayerStanding && DistanceSquared(player.position, previous, next) <= 0.33f * 0.33f)
            {
                receiveAttack((Vector2)player.position - heading, 12);
                break;
            }
            previous = next;
            yield return null;
        }
        Destroy(obj);
    }

    private IEnumerator Dash()
    {
        Vector2 start = bossBody.position;
        Vector2 heading = ((Vector2)player.position - start).normalized;
        if (heading.sqrMagnitude < 0.01f) yield break;
        const float duration = 0.48f;
        float speed = movement.MoveSpeed * 3.2f;
        Vector2 end = ClampToArena(start + heading * (speed * duration));
        var mark = Telegraph(start, end, 0.55f);
        GameplayAudio.Play(this, 115, GameplayAudio.Phase.Windup);
        yield return new WaitForSeconds(0.70f);
        Destroy(mark.gameObject);
        bool hit = false;
        GameplayAudio.Play(this, 115, GameplayAudio.Phase.Travel);
        for (float elapsed = 0f; elapsed < duration && CanAttack; elapsed += Time.fixedDeltaTime)
        {
            Vector2 next = ClampToArena(bossBody.position + heading * (movement.MoveSpeed * 3.2f * Time.fixedDeltaTime));
            if (!hit && PlayerStanding &&
                DistanceSquared(player.position, bossBody.position, next) <= 0.65f * 0.65f)
            {
                hit = true;
                receiveAttack(bossBody.position, 20);
            }
            bossBody.MovePosition(next);
            yield return new WaitForFixedUpdate();
        }
    }

    private LineRenderer Telegraph(Vector2 start, Vector2 end, float width)
    {
        var obj = new GameObject("Boss attack warning");
        obj.transform.SetParent(transform);
        var line = obj.AddComponent<LineRenderer>();
        line.sharedMaterial = material;
        line.startColor = new Color(1f, 0.2f, 0.12f, 0.75f);
        line.endColor = new Color(1f, 0.5f, 0.15f, 0.25f);
        line.widthMultiplier = width;
        line.sortingOrder = 4;
        line.positionCount = 2;
        line.SetPosition(0, start);
        line.SetPosition(1, end);
        return line;
    }

    private Vector2 ClampToArena(Vector2 position)
    {
        Vector2 local = position - arenaOffset;
        return arenaOffset + new Vector2(Mathf.Clamp(local.x, -7.1f, 7.1f), Mathf.Clamp(local.y, -4f, 4f));
    }

    private static float DistanceSquared(Vector2 point, Vector2 from, Vector2 to)
    {
        Vector2 segment = to - from;
        float t = Mathf.Clamp01(Vector2.Dot(point - from, segment) / Mathf.Max(segment.sqrMagnitude, 0.0001f));
        return (point - (from + segment * t)).sqrMagnitude;
    }
}
