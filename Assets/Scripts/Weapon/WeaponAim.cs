using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponAim : MonoBehaviour
{
    [Header("Shooting")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 0.2f;

    private Camera mainCamera;
    private SpriteRenderer spriteRenderer;
    private float nextFireTime;
    private float progressionDamageMultiplier = 1f;
    internal bool AimFromArena { get; set; }
    public float ProgressionDamageMultiplier => progressionDamageMultiplier;

    public void SetProgressionDamageMultiplier(float value) =>
        progressionDamageMultiplier = Mathf.Max(0f, value);

    private void Awake()
    {
        mainCamera = Camera.main;
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        if (AimFromArena) return;
        RotateTowardsMouse();
        Shoot();
    }

    internal void RotateTowardsMouse()
    {
        if (mainCamera == null || Mouse.current == null)
        {
            return;
        }

        // Lấy vị trí chuột trên màn hình
        Vector2 mouseScreenPosition =
            Mouse.current.position.ReadValue();

        // Chuyển vị trí chuột sang World Position
        Vector3 mouseWorldPosition =
            mainCamera.ScreenToWorldPoint(
                new Vector3(
                    mouseScreenPosition.x,
                    mouseScreenPosition.y,
                    -mainCamera.transform.position.z
                )
            );

        RotateTowards(mouseWorldPosition);
    }

    internal void RotateTowards(Vector3 worldPosition)
    {
        Vector2 aimDirection = worldPosition - transform.position;
        if (aimDirection.sqrMagnitude < .000001f) return;

        // Tính góc xoay
        float angle =
            Mathf.Atan2(
                aimDirection.y,
                aimDirection.x
            ) * Mathf.Rad2Deg;

        // Xoay súng
        transform.rotation =
            Quaternion.Euler(0f, 0f, angle);

        // Lật sprite khi súng quay sang trái
        if (spriteRenderer != null)
        {
            spriteRenderer.flipY =
                angle > 90f || angle < -90f;
        }
    }

private void Shoot()
{
    if (bulletPrefab == null || firePoint == null)
    {
        return;
    }

    if (Time.time < nextFireTime)
    {
        return;
    }

    GameObject bulletObject = Instantiate(
        bulletPrefab,
        firePoint.position,
        firePoint.rotation
    );

    Bullet bullet = bulletObject.GetComponent<Bullet>();
    if (bullet != null) bullet.SetDamageMultiplier(progressionDamageMultiplier);

    nextFireTime = Time.time + fireRate;
}
}
