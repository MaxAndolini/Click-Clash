using System.Collections;
using UnityEngine;

public class CameraShake2D : MonoBehaviour
{
    [Header("Shake")] [SerializeField] private float magnitude = 0.08f;

    [SerializeField] private float duration = 0.08f;

    private Vector3 _basePos;
    private Coroutine _co;
    public static CameraShake2D Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
        _basePos = transform.localPosition;
    }

    public void ShakeSmall()
    {
        Shake(magnitude, duration);
    }

    private void Shake(float mag, float dur)
    {
        if (_co != null) StopCoroutine(_co);
        _co = StartCoroutine(Routine(mag, dur));
    }

    private IEnumerator Routine(float mag, float dur)
    {
        _basePos = transform.localPosition;
        var t = 0f;

        while (t < dur)
        {
            var x = Random.Range(-1f, 1f) * mag;
            var y = Random.Range(-1f, 1f) * mag;
            transform.localPosition = _basePos + new Vector3(x, y, 0f);

            t += Time.unscaledDeltaTime;
            yield return null;
        }

        transform.localPosition = _basePos;
        _co = null;
    }
}