using System;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [Header("Score")] [SerializeField] private int score;

    [Header("Combo")] [SerializeField] private int combo = 1;

    [SerializeField] private float comboWindow = 2.2f;

    private float _comboTimer;

    public int Score => score;
    public int Combo => combo;

    private void Update()
    {
        if (combo <= 1) return;
        _comboTimer -= Time.deltaTime;
        if (!(_comboTimer <= 0f)) return;
        combo = 1;
        OnComboChanged?.Invoke();
    }

    public event Action OnScoreChanged;
    public event Action OnComboChanged;

    public void AddKill(int basePoints)
    {
        if (combo < 1) combo = 1;
        _comboTimer = comboWindow;

        var gained = basePoints * combo;
        score += gained;

        combo++;
        OnScoreChanged?.Invoke();
        OnComboChanged?.Invoke();
    }
}