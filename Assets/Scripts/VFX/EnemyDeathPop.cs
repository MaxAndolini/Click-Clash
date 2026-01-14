using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class EnemyDeathPop : MonoBehaviour
{
    [Header("Death Pop")] [SerializeField] private float duration = 0.14f;

    [SerializeField] private float scaleUp = 1.25f;
    private Vector3 _baseScale;

    private SpriteRenderer _sr;

    private void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        _baseScale = transform.localScale;
    }

    public void PlayAndDestroy()
    {
        StopAllCoroutines();
        StartCoroutine(Routine());
    }

    private IEnumerator Routine()
    {
        var baseCol = _sr.color;
        var a = _baseScale;
        var b = _baseScale * scaleUp;

        var t = 0f;
        while (t < duration)
        {
            var k = t / duration;
            k = 1f - Mathf.Pow(1f - k, 3f);

            transform.localScale = Vector3.Lerp(a, b, k);
            _sr.color = new Color(baseCol.r, baseCol.g, baseCol.b, Mathf.Lerp(1f, 0f, k));

            t += Time.unscaledDeltaTime;
            yield return null;
        }

        Destroy(gameObject);
    }
}