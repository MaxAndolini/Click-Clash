using UnityEngine;
using UnityEngine.UI;

public class DeathScreenUI : MonoBehaviour
{
    [Header("References")] [SerializeField]
    private GameObject root;

    [SerializeField] private Button playAgainButton;

    private void Awake()
    {
        if (playAgainButton != null)
            playAgainButton.onClick.AddListener(() => GameManager.Instance?.RestartScene());
    }

    public void Show()
    {
        if (root != null) root.SetActive(true);
    }

    public void HideImmediate()
    {
        if (root != null) root.SetActive(false);
    }
}