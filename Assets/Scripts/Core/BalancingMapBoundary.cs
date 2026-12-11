using UnityEngine;

// Applies only to actors and cameras bound to the current BalancingTest map.
[DefaultExecutionOrder(1000)]
internal sealed class BalancingMapBoundary : MonoBehaviour
{
    private Rect area;
    private Rigidbody2D body;
    private Collider2D hitbox;
    private Camera view;
    private float wantedZoom, lastZoom;

    internal static BalancingMapBoundary Bind(GameObject target, Rect area)
    {
        if (!target.TryGetComponent(out BalancingMapBoundary boundary))
            boundary = target.AddComponent<BalancingMapBoundary>();
        boundary.area = area;
        return boundary;
    }

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        hitbox = GetComponent<Collider2D>();
        view = GetComponent<Camera>();
        if (view != null) wantedZoom = lastZoom = view.orthographicSize;
    }

    internal static Vector2 ClampWithin(Rect area, Vector2 point, Vector2 padding)
    {
        float x = Mathf.Max(0f, area.width * .5f - padding.x);
        float y = Mathf.Max(0f, area.height * .5f - padding.y);
        Vector2 center = area.center;
        return new Vector2(Mathf.Clamp(point.x, center.x - x, center.x + x),
            Mathf.Clamp(point.y, center.y - y, center.y + y));
    }

    internal static Vector2 ClampIfBound(Component actor, Vector2 position) =>
        actor.TryGetComponent(out BalancingMapBoundary boundary) ? boundary.ClampActor(position) : position;

    internal Vector2 ClampActor(Vector2 position)
    {
        if (hitbox == null || !hitbox.enabled) return ClampWithin(area, position, Vector2.zero);
        Bounds shape = hitbox.bounds;
        Vector2 offset = (Vector2)(shape.center - transform.position);
        return ClampWithin(area, position + offset, shape.extents) - offset;
    }

    private void FixedUpdate()
    {
        if (body != null) KeepActorInside();
    }

    private void LateUpdate()
    {
        if (view != null) KeepCameraInside();
        else KeepActorInside();
    }

    private void KeepActorInside()
    {
        Vector2 origin = body != null ? body.position : (Vector2)transform.position;
        Vector2 inside = ClampActor(origin);
        if ((inside - origin).sqrMagnitude < 0.000001f) return;
        if (body != null)
        {
            body.position = inside;
            Vector2 speed = body.linearVelocity;
            if ((inside.x - origin.x) * speed.x < 0f) speed.x = 0f;
            if ((inside.y - origin.y) * speed.y < 0f) speed.y = 0f;
            body.linearVelocity = speed;
        }
        else transform.position = new Vector3(inside.x, inside.y, transform.position.z);
    }

    internal static float FitZoom(Rect area, float desired, float aspect) =>
        Mathf.Min(desired, Mathf.Min(area.height * .5f, area.width * .5f / Mathf.Max(.01f, aspect)));

    internal void KeepCameraInside()
    {
        if (view == null || !view.orthographic) return;
        if (!Mathf.Approximately(view.orthographicSize, lastZoom)) wantedZoom = view.orthographicSize;
        lastZoom = FitZoom(area, wantedZoom, view.aspect);
        view.orthographicSize = lastZoom;

        Vector2 center = ClampWithin(area, transform.position,
            new Vector2(lastZoom * view.aspect, lastZoom));
        transform.position = new Vector3(center.x, center.y, transform.position.z);
    }
}
