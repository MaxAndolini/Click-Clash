using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class VFXImpact : MonoBehaviour
{
    [Header("Impact")] [SerializeField] private float duration = 0.18f;

    [SerializeField] private float startScale = 0.25f;
    [SerializeField] private float endScale = 0.9f;
    [Range(0f, 1f)] [SerializeField] private float startAlpha = 0.9f;
    [Range(0f, 1f)] [SerializeField] private float endAlpha;
    private Coroutine _co;

    private SpriteRenderer _sr;

    private void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
    }

    public void Play()
    {
        if (_co != null) StopCoroutine(_co);
        _co = StartCoroutine(Routine());
    }

    private IEnumerator Routine()
    {
        transform.localScale = Vector3.one * startScale;
        var c = _sr.color;
        c.a = startAlpha;
        _sr.color = c;

        var t = 0f;
        while (t < duration)
        {
            var k = t / duration;
            k = 1f - Mathf.Pow(1f - k, 3f);

            var s = Mathf.Lerp(startScale, endScale, k);
            transform.localScale = Vector3.one * s;

            var cc = _sr.color;
            cc.a = Mathf.Lerp(startAlpha, endAlpha, k);
            _sr.color = cc;

            t += Time.unscaledDeltaTime;
            yield return null;
        }

        _co = null;

        if (SimplePool.Instance != null && SimplePool.Instance.IsPooledInstance(gameObject))
            SimplePool.Instance.Despawn(gameObject);
        else
            Destroy(gameObject);
    }
}