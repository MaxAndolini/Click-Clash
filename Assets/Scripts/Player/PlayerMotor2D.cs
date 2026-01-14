using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMotor2D : MonoBehaviour
{
    [Header("Movement")] [SerializeField] private float moveSpeed = 6f;

    [SerializeField] private float arriveThreshold = 0.08f;
    [SerializeField] private float slowdownDistance = 1.2f;

    [Header("Feel (Subtle)")] [Range(0f, 20f)] [SerializeField]
    private float rotationFeedback = 6f;

    [Range(0f, 0.2f)] [SerializeField] private float scalePunch = 0.06f;
    [SerializeField] private float feedbackReturnSpeed = 10f;

    private Vector3 _baseScale;
    private float _currentRot;
    private bool _hasTarget;

    private Rigidbody2D _rb;
    private Vector2 _target;

    public bool IsMoving { get; private set; }

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _baseScale = transform.localScale;
        _target = _rb.position;
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing)
        {
            _rb.linearVelocity = Vector2.zero;
            return;
        }

        if (!_hasTarget)
        {
            ApplyIdleFeedback();
            return;
        }

        var pos = _rb.position;
        var to = _target - pos;
        var dist = to.magnitude;

        if (dist <= arriveThreshold)
        {
            _rb.MovePosition(_target);
            _hasTarget = false;
            IsMoving = false;

            ApplyArriveFeedback();
            OnArrived?.Invoke();
            return;
        }

        var t = Mathf.Clamp01(dist / Mathf.Max(0.0001f, slowdownDistance));
        var eased = t * t * (3f - 2f * t);
        var speed = moveSpeed * Mathf.Lerp(0.25f, 1f, eased);

        var dir = to / Mathf.Max(0.0001f, dist);
        var next = pos + dir * speed * Time.fixedDeltaTime;
        _rb.MovePosition(next);

        ApplyMoveFeedback(dir, speed);
    }

    public event Action OnArrived;
    public event Action OnMoveStarted;

    public void SetTarget(Vector2 worldPos)
    {
        _target = worldPos;
        _hasTarget = true;

        if (!IsMoving)
        {
            IsMoving = true;
            OnMoveStarted?.Invoke();
        }
    }

    private void ApplyMoveFeedback(Vector2 dir, float speed)
    {
        var targetRot = -dir.x * rotationFeedback;
        _currentRot = Mathf.Lerp(_currentRot, targetRot, Time.fixedDeltaTime * 12f);
        transform.rotation = Quaternion.Euler(0, 0, _currentRot);

        var punch = Mathf.Clamp01(speed / Mathf.Max(0.01f, moveSpeed));
        var sx = 1f + scalePunch * punch;
        var sy = 1f - scalePunch * 0.6f * punch;

        var desired = new Vector3(_baseScale.x * sx, _baseScale.y * sy, _baseScale.z);
        transform.localScale = Vector3.Lerp(transform.localScale, desired, Time.fixedDeltaTime * feedbackReturnSpeed);
    }

    private void ApplyArriveFeedback()
    {
        transform.rotation = Quaternion.identity;
        transform.localScale = _baseScale;
        _currentRot = 0f;
    }

    private void ApplyIdleFeedback()
    {
        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.identity, Time.fixedDeltaTime * 10f);
        transform.localScale = Vector3.Lerp(transform.localScale, _baseScale, Time.fixedDeltaTime * 10f);
        _currentRot = Mathf.Lerp(_currentRot, 0f, Time.fixedDeltaTime * 10f);
    }
}