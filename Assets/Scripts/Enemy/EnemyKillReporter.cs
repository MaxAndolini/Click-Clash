using UnityEngine;

public class EnemyKillReporter : MonoBehaviour
{
    [Header("References")] [SerializeField]
    private Health health;

    [SerializeField] private ScoreManager scoreManager;

    [Header("Score")] [SerializeField] private int points = 10;

    private void Reset()
    {
        health = GetComponent<Health>();
    }

    private void Start()
    {
        if (scoreManager == null) scoreManager = FindFirstObjectByType<ScoreManager>();
    }

    private void OnEnable()
    {
        if (health != null) health.OnDied += OnDied;
    }

    private void OnDisable()
    {
        if (health != null) health.OnDied -= OnDied;
    }

    private void OnDied(Health h)
    {
        scoreManager?.AddKill(points);

        var pop = GetComponent<EnemyDeathPop>();
        if (pop != null) pop.PlayAndDestroy();
        else Destroy(gameObject);
    }
}