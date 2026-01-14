using System.Collections;
using UnityEngine;

public class PlayerAutoShooter : MonoBehaviour
{
    [Header("References")] [SerializeField]
    private PlayerMotor2D motor;

    [SerializeField] private Transform firePoint;

    [Header("Projectile")] [SerializeField]
    private BulletProjectile bulletPrefab;

    [SerializeField] private VFXImpact impactPrefab;

    [Header("Stats")] [Range(0.05f, 1f)] [SerializeField]
    private float fireRate = 0.22f;

    [SerializeField] private int damage = 20;
    [SerializeField] private float bulletSpeed = 12f;
    [SerializeField] private float bulletSpawnOffset = 0.35f;

    [Header("Feel")] [Range(1f, 2f)] [SerializeField]
    private float bulletSpawnPopScale = 1.25f;

    [SerializeField] private float bulletSpawnPopTime = 0.08f;

    private bool _canShoot;
    private Coroutine _fireLoop;

    private void Reset()
    {
        motor = GetComponent<PlayerMotor2D>();
    }

    private void Start()
    {
        if (firePoint == null) firePoint = transform;
        StopShooting();
    }

    private void OnEnable()
    {
        if (motor == null) return;
        motor.OnArrived += OnArrived;
        motor.OnMoveStarted += OnMoveStarted;
    }

    private void OnDisable()
    {
        if (motor == null) return;
        motor.OnArrived -= OnArrived;
        motor.OnMoveStarted -= OnMoveStarted;
    }

    private void OnMoveStarted()
    {
        StopShooting();
    }

    private void OnArrived()
    {
        StartShooting();
    }

    private void StartShooting()
    {
        _canShoot = true;
        _fireLoop ??= StartCoroutine(FireRoutine());
    }

    private void StopShooting()
    {
        _canShoot = false;
        if (_fireLoop == null) return;
        StopCoroutine(_fireLoop);
        _fireLoop = null;
    }

    private IEnumerator FireRoutine()
    {
        var nextTime = 0f;

        while (_canShoot)
        {
            if ((GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) ||
                (motor != null && motor.IsMoving))
            {
                yield return null;
                continue;
            }

            if (Time.time >= nextTime)
            {
                var target = EnemyRegistry.GetClosest(transform.position);
                if (target != null) FireAt(target.transform.position);
                nextTime = Time.time + fireRate;
            }

            yield return null;
        }
    }

    private void FireAt(Vector3 targetPos)
    {
        var origin = firePoint != null ? firePoint.position : transform.position;
        var dir = targetPos - origin;
        dir.z = 0f;
        if (dir.sqrMagnitude < 0.0001f) dir = Vector3.right;
        dir.Normalize();

        var spawnPos = origin + dir * bulletSpawnOffset;

        var bullet = SimplePool.Instance != null
            ? SimplePool.Instance.Spawn(bulletPrefab, spawnPos, Quaternion.identity)
            : Instantiate(bulletPrefab, spawnPos, Quaternion.identity);

        bullet.Init(dir, bulletSpeed, damage, impactPrefab);
        bullet.PlaySpawnPop(bulletSpawnPopScale, bulletSpawnPopTime);
    }
}