using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class VFXTelegraph : MonoBehaviour
{
    [Header("Telegraph")] [SerializeField] private float startScale = 0.3f;

    [SerializeField] private float endScale = 1.1f;
    [SerializeField] private float startAlpha = 0.75f;
    [SerializeField] private float endAlpha;

    private SpriteRenderer _sr;

    private void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
    }

    public void Play(float duration, Action onComplete)
    {
        StopAllCoroutines();
        StartCoroutine(Routine(duration, onComplete));
    }

    private IEnumerator Routine(float duration, Action onComplete)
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

        onComplete?.Invoke();

        if (SimplePool.Instance != null && SimplePool.Instance.IsPooledInstance(gameObject))
            SimplePool.Instance.Despawn(gameObject);
        else
            Destroy(gameObject);
    }
}