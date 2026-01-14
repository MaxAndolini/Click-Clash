using TMPro;
using UnityEngine;

public class UIScoreView : MonoBehaviour
{
    [Header("References")] [SerializeField]
    private ScoreManager scoreManager;

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI comboText;

    private void OnEnable()
    {
        if (scoreManager != null)
        {
            scoreManager.OnScoreChanged += Refresh;
            scoreManager.OnComboChanged += Refresh;
        }

        Refresh();
    }

    private void OnDisable()
    {
        if (scoreManager == null) return;
        scoreManager.OnScoreChanged -= Refresh;
        scoreManager.OnComboChanged -= Refresh;
    }

    private void Refresh()
    {
        if (scoreManager == null) return;

        if (scoreText != null)
            scoreText.text = $"Score: {scoreManager.Score}";

        if (comboText != null)
        {
            comboText.text = scoreManager.Combo <= 1 ? "" : $"Combo x{scoreManager.Combo}";
        }
    }
}