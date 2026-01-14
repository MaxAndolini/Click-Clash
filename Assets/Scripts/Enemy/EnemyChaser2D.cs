using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyChaser2D : MonoBehaviour
{
    [Header("Chase")] [SerializeField] private float moveSpeed = 2.6f;

    private Transform _player;

    private Rigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;
        if (_player == null) return;

        var pos = _rb.position;
        var to = (Vector2)_player.position - pos;
        var dist = to.magnitude;
        if (dist < 0.0001f) return;

        var dir = to / dist;
        _rb.MovePosition(pos + dir * moveSpeed * Time.fixedDeltaTime);
    }

    private void OnEnable()
    {
        EnemyRegistry.Register(this);
        _player = GameObject.FindWithTag("Player")?.transform;
    }

    private void OnDisable()
    {
        EnemyRegistry.Unregister(this);
    }
}