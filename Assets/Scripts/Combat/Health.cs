using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public event Action<Health, int> OnDamaged;
    public event Action<Health> OnDied;

    [Header("Health")]
    [SerializeField] private int maxHp = 100;

    [Header("Runtime (Read Only)")]
    [SerializeField] private int currentHp;

    private bool _dead;

    public int MaxHp => maxHp;
    public int CurrentHp => currentHp;
    public float Normalized => maxHp <= 0 ? 0f : (float)currentHp / maxHp;

    private void Awake()
    {
        ResetToFull();
    }

    private void OnEnable()
    {
        ResetToFull();
    }

    private void ResetToFull()
    {
        _dead = false;
        currentHp = maxHp;
        OnDamaged?.Invoke(this, 0);
    }

    public void TakeDamage(int amount)
    {
        if (_dead || amount <= 0) return;

        currentHp = Mathf.Max(0, currentHp - amount);
        OnDamaged?.Invoke(this, amount);

        if (currentHp <= 0)
        {
            _dead = true;
            OnDied?.Invoke(this);
        }
    }
}