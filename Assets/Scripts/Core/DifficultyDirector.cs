using UnityEngine;

public class DifficultyDirector : MonoBehaviour
{
    [Header("References")] [SerializeField]
    private EnemySpawner spawner;

    [Header("Ramp")] [Tooltip("Every X seconds, difficulty steps up.")] [SerializeField]
    private float stepEverySeconds = 12f;

    [Tooltip("Spawner interval decreases by this per step.")] [SerializeField]
    private float intervalDecreasePerStep = 0.06f;

    [Tooltip("Minimum spawn interval clamp.")] [SerializeField]
    private float minInterval = 0.28f;

    private float _nextStep;
    private int _step;

    private void Start()
    {
        _nextStep = Time.time + stepEverySeconds;
        _step = 0;
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;
        if (spawner == null) return;

        if (!(Time.time >= _nextStep)) return;
        _step++;
        var newInterval = Mathf.Max(minInterval, spawner.SpawnInterval - intervalDecreasePerStep);
        spawner.SpawnInterval = newInterval;

        _nextStep = Time.time + stepEverySeconds;
    }
}