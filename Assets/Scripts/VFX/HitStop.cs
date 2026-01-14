using System.Collections;
using UnityEngine;

public class HitStop : MonoBehaviour
{
    [Header("Hit Stop")] [Range(0.02f, 0.12f)] [SerializeField]
    private float duration = 0.055f;

    [Range(0.02f, 1f)] [SerializeField] private float timeScale = 0.12f;
    [SerializeField] private float cooldown = 0.05f;
    private Coroutine _co;

    private float _lastTime;
    public static HitStop Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    public void Pulse()
    {
        if (Time.unscaledTime - _lastTime < cooldown) return;
        _lastTime = Time.unscaledTime;

        if (_co != null) StopCoroutine(_co);
        _co = StartCoroutine(Routine());
    }

    private IEnumerator Routine()
    {
        var prev = Time.timeScale;
        Time.timeScale = timeScale;

        var t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            yield return null;
        }

        Time.timeScale = prev;
        _co = null;
    }
}