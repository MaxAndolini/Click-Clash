using UnityEngine;

public class ArenaBounds2D : MonoBehaviour
{
    [Header("Arena Rect")] [SerializeField]
    private Vector2 center = Vector2.zero;

    [SerializeField] private Vector2 size = new(14f, 9f);
    private static ArenaBounds2D Instance { get; set; }

    private void Awake()
    {
        Instance = this;
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0.25f, 0.9f, 1f, 0.25f);
        Gizmos.DrawWireCube(center, size);
    }
#endif

    public static Vector2 Clamp(Vector2 p)
    {
        if (Instance == null) return p;

        var c = Instance.center;
        var s = Instance.size;

        var halfX = s.x * 0.5f;
        var halfY = s.y * 0.5f;

        var x = Mathf.Clamp(p.x, c.x - halfX, c.x + halfX);
        var y = Mathf.Clamp(p.y, c.y - halfY, c.y + halfY);
        return new Vector2(x, y);
    }
}