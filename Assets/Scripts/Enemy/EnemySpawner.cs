using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Prefab")] [SerializeField] private EnemyChaser2D enemyPrefab;

    [Header("Telegraph")] [SerializeField]
    private VFXTelegraph telegraphPrefab;

    [SerializeField] private float telegraphTime = 0.22f;

    [Header("Spawn Timing")] [SerializeField]
    private float spawnInterval = 0.9f;

    [Header("Spawn Area (World)")] [SerializeField]
    private Vector2 center = Vector2.zero;

    [SerializeField] private Vector2 size = new(14f, 9f);
    [SerializeField] private bool spawnOnEdges = true;

    [Header("References")] [SerializeField]
    private Transform enemiesParent;

    private float _nextSpawn;

    public float SpawnInterval
    {
        get => spawnInterval;
        set => spawnInterval = Mathf.Max(0.15f, value);
    }

    private void Start()
    {
        _nextSpawn = Time.time + 0.25f;

        if (enemiesParent != null) return;
        var go = GameObject.Find("Enemies");
        if (go != null) enemiesParent = go.transform;
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;

        if (!(Time.time >= _nextSpawn)) return;
        var pos = GetSpawnPos();

        if (telegraphPrefab != null)
        {
            var t = SimplePool.Instance != null
                ? SimplePool.Instance.Spawn(telegraphPrefab, pos, Quaternion.identity)
                : Instantiate(telegraphPrefab, pos, Quaternion.identity);

            t.Play(telegraphTime, () => SpawnEnemyNow(pos));
        }
        else
        {
            SpawnEnemyNow(pos);
        }

        _nextSpawn = Time.time + spawnInterval;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.7f, 0.2f, 0.35f);
        Gizmos.DrawWireCube(center, size);
    }
#endif

    private void SpawnEnemyNow(Vector2 pos)
    {
        if (enemyPrefab == null) return;
        Instantiate(enemyPrefab, pos, Quaternion.identity, enemiesParent);
    }

    private Vector2 GetSpawnPos()
    {
        if (!spawnOnEdges)
        {
            var x = center.x + Random.Range(-size.x * 0.5f, size.x * 0.5f);
            var y = center.y + Random.Range(-size.y * 0.5f, size.y * 0.5f);
            return ArenaBounds2D.Clamp(new Vector2(x, y));
        }

        var halfX = size.x * 0.5f;
        var halfY = size.y * 0.5f;

        var side = Random.Range(0, 4);
        var p = side switch
        {
            0 => new Vector2(center.x + Random.Range(-halfX, halfX), center.y + halfY),
            1 => new Vector2(center.x + Random.Range(-halfX, halfX), center.y - halfY),
            2 => new Vector2(center.x - halfX, center.y + Random.Range(-halfY, halfY)),
            _ => new Vector2(center.x + halfX, center.y + Random.Range(-halfY, halfY))
        };

        return ArenaBounds2D.Clamp(p);
    }
}