using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class BulletProjectile : MonoBehaviour
{
    [Header("Lifetime")] [SerializeField] private float lifetime = 2.2f;

    [Header("Visual Scale")]
    [SerializeField]
    private float baseScale = 0.65f;

    private Vector3 _baseScaleVec;

    private int _damage;
    private Vector3 _dir;
    private int _enemyLayer;
    private VFXImpact _impactPrefab;
    private Coroutine _lifeCo;
    private float _speed;

    private void Awake()
    {
        _enemyLayer = LayerMask.NameToLayer("Enemy");
        _baseScaleVec = Vector3.one * baseScale;
    }

    private void OnEnable()
    {
        transform.localScale = _baseScaleVec;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;
        if (other.gameObject.layer != _enemyLayer) return;

        var hp = other.GetComponent<Health>();
        if (hp != null)
        {
            hp.TakeDamage(_damage);
            HitStop.Instance?.Pulse();
            CameraShake2D.Instance?.ShakeSmall();
        }

        SpawnImpact(other.ClosestPoint(transform.position));
        Despawn();
    }

    private void OnValidate()
    {
        _baseScaleVec = Vector3.one * Mathf.Max(0.01f, baseScale);
    }

    public void Init(Vector3 direction, float bulletSpeed, int bulletDamage, VFXImpact impact)
    {
        _dir = direction;
        _speed = bulletSpeed;
        _damage = bulletDamage;
        _impactPrefab = impact;

        if (_lifeCo != null) StopCoroutine(_lifeCo);
        _lifeCo = StartCoroutine(LifeRoutine());
    }

    private IEnumerator LifeRoutine()
    {
        var t = 0f;
        while (t < lifetime)
        {
            transform.position += _dir * (_speed * Time.deltaTime);
            t += Time.deltaTime;
            yield return null;
        }

        Despawn();
    }

    public void PlaySpawnPop(float popScale, float popTime)
    {
        StartCoroutine(SpawnPopRoutine(popScale, popTime));
    }

    private IEnumerator SpawnPopRoutine(float popScale, float popTime)
    {
        var a = _baseScaleVec * popScale;
        var b = _baseScaleVec;

        transform.localScale = a;

        var t = 0f;
        while (t < popTime)
        {
            var k = t / popTime;
            k = 1f - Mathf.Pow(1f - k, 3f);
            transform.localScale = Vector3.Lerp(a, b, k);
            t += Time.unscaledDeltaTime;
            yield return null;
        }

        transform.localScale = b;
    }

    private void SpawnImpact(Vector3 at)
    {
        if (_impactPrefab == null) return;

        var vfx = SimplePool.Instance != null
            ? SimplePool.Instance.Spawn(_impactPrefab, at, Quaternion.identity)
            : Instantiate(_impactPrefab, at, Quaternion.identity);

        vfx.Play();
    }

    private void Despawn()
    {
        if (_lifeCo != null)
        {
            StopCoroutine(_lifeCo);
            _lifeCo = null;
        }

        if (SimplePool.Instance != null && SimplePool.Instance.IsPooledInstance(gameObject))
            SimplePool.Instance.Despawn(gameObject);
        else
            Destroy(gameObject);
    }
}