using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class FlashOnHit : MonoBehaviour
{
    [Header("References")] [SerializeField]
    private Health health;

    [SerializeField] private SpriteRenderer sr;

    [Header("Flash")] [SerializeField] private Color flashColor = Color.white;

    [Range(0.03f, 0.2f)] [SerializeField] private float flashTime = 0.08f;

    private Color _baseColor;
    private Coroutine _co;

    private void Awake()
    {
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        _baseColor = sr.color;
    }

    private void Reset()
    {
        sr = GetComponent<SpriteRenderer>();
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        if (health != null) health.OnDamaged += OnDamaged;
    }

    private void OnDisable()
    {
        if (health != null) health.OnDamaged -= OnDamaged;
    }

    private void OnDamaged(Health h, int dmg)
    {
        if (_co != null) StopCoroutine(_co);
        _co = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        sr.color = flashColor;
        var t = 0f;
        while (t < flashTime)
        {
            t += Time.unscaledDeltaTime;
            yield return null;
        }

        sr.color = _baseColor;
        _co = null;
    }
}