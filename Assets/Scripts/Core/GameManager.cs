using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    Playing,
    Dead
}

public class GameManager : MonoBehaviour
{
    [Header("State")] [SerializeField] private GameState state = GameState.Playing;

    [Header("References")] [SerializeField]
    private Health playerHealth;

    [SerializeField] private DeathScreenUI deathScreenUI;
    [SerializeField] private EnemySpawner enemySpawner;
    public static GameManager Instance { get; private set; }

    public GameState State => state;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        SetState(GameState.Playing);
        if (deathScreenUI != null) deathScreenUI.HideImmediate();
    }

    private void OnEnable()
    {
        if (playerHealth != null)
            playerHealth.OnDied += HandlePlayerDied;
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.OnDied -= HandlePlayerDied;
    }

    private void HandlePlayerDied(Health h)
    {
        if (state == GameState.Dead) return;

        SetState(GameState.Dead);

        if (enemySpawner != null) enemySpawner.enabled = false;
        if (deathScreenUI != null) deathScreenUI.Show();
    }

    public void RestartScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void SetState(GameState newState)
    {
        state = newState;
    }
}