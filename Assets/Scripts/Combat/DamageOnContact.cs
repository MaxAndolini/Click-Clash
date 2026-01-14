using UnityEngine;

public class DamageOnContact : MonoBehaviour
{
    [Header("Damage")] [SerializeField] private int damage = 25;

    [Header("Self Destruct")] [SerializeField]
    private bool destroyOnHit = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;
        if (!other.CompareTag("Player")) return;

        var hp = other.GetComponent<Health>();
        if (hp != null)
        {
            hp.TakeDamage(damage);
            HitStop.Instance?.Pulse();
            CameraShake2D.Instance?.ShakeSmall();
        }

        if (!destroyOnHit) return;
        var pop = GetComponent<EnemyDeathPop>();
        if (pop != null) pop.PlayAndDestroy();
        else Destroy(gameObject);
    }
}