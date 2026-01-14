using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIHealthView : MonoBehaviour
{
    [Header("References")] [SerializeField]
    private Health targetHealth;

    [SerializeField] private Image fillImage;
    [SerializeField] private Image lagFillImage;
    [SerializeField] private TextMeshProUGUI hpText;

    [Header("Lag Tween")] [SerializeField] private float lagDelay = 0.10f;

    [SerializeField] private float lagSpeed = 2.8f;

    [Header("Colors")] [SerializeField] private Color high = new(0.25f, 0.95f, 0.55f, 1f);

    [SerializeField] private Color mid = new(1f, 0.85f, 0.25f, 1f);
    [SerializeField] private Color low = new(1f, 0.35f, 0.35f, 1f);

    private float _lagTimer;

    private void Update()
    {
        if (targetHealth == null || lagFillImage == null || fillImage == null) return;

        if (_lagTimer > 0f)
        {
            _lagTimer -= Time.unscaledDeltaTime;
            return;
        }

        var target = fillImage.fillAmount;
        var current = lagFillImage.fillAmount;

        lagFillImage.fillAmount = Mathf.MoveTowards(current, target, lagSpeed * Time.unscaledDeltaTime);
    }

    private void OnEnable()
    {
        if (targetHealth != null)
        {
            targetHealth.OnDamaged += OnDamaged;
            targetHealth.OnDied += OnDied;
        }

        RefreshImmediate();
    }

    private void OnDisable()
    {
        if (targetHealth != null)
        {
            targetHealth.OnDamaged -= OnDamaged;
            targetHealth.OnDied -= OnDied;
        }
    }

    private void OnDamaged(Health h, int dmg)
    {
        RefreshImmediate();
        _lagTimer = lagDelay;
    }

    private void OnDied(Health h)
    {
        RefreshImmediate();
        _lagTimer = 0f;
    }

    private void RefreshImmediate()
    {
        if (targetHealth == null) return;

        var n = Mathf.Clamp01(targetHealth.Normalized);

        if (fillImage != null) fillImage.fillAmount = n;
        if (lagFillImage != null && lagFillImage.fillAmount < n) lagFillImage.fillAmount = n;

        if (hpText != null) hpText.text = $"{targetHealth.CurrentHp} / {targetHealth.MaxHp}";

        if (fillImage != null)
        {
            var c = n < 0.5f
                ? Color.Lerp(low, mid, n / 0.5f)
                : Color.Lerp(mid, high, (n - 0.5f) / 0.5f);

            fillImage.color = c;
        }
    }
}