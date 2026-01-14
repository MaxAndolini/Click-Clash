using System.Collections.Generic;
using UnityEngine;

public class SimplePool : MonoBehaviour
{
    [Header("Optional Parents")] [SerializeField]
    private Transform projectilesParent;

    [SerializeField] private Transform vfxParent;
    private readonly HashSet<GameObject> _pooledInstances = new();

    private readonly Dictionary<GameObject, Stack<GameObject>> _pools = new(32);
    public static SimplePool Instance { get; private set; }

    private void Awake()
    {
        Instance = this;

        if (projectilesParent == null) projectilesParent = GameObject.Find("Projectiles")?.transform;
        if (vfxParent == null) vfxParent = GameObject.Find("VFX")?.transform;
    }

    public bool IsPooledInstance(GameObject instance)
    {
        return _pooledInstances.Contains(instance);
    }

    public T Spawn<T>(T prefab, Vector3 pos, Quaternion rot) where T : Component
    {
        var key = prefab.gameObject;

        if (!_pools.TryGetValue(key, out var stack))
        {
            stack = new Stack<GameObject>(32);
            _pools.Add(key, stack);
        }

        GameObject go;
        if (stack.Count > 0)
        {
            go = stack.Pop();
            go.transform.SetPositionAndRotation(pos, rot);
            go.SetActive(true);
        }
        else
        {
            go = Instantiate(key, pos, rot);
            _pooledInstances.Add(go);

            var member = go.GetComponent<PoolMember>();
            if (member == null) member = go.AddComponent<PoolMember>();
            member.prefabKey = key;
        }

        if (projectilesParent != null && go.GetComponent<BulletProjectile>() != null)
            go.transform.SetParent(projectilesParent);
        else if (vfxParent != null && (go.GetComponent<VFXImpact>() != null || go.GetComponent<VFXTelegraph>() != null))
            go.transform.SetParent(vfxParent);

        return go.GetComponent<T>();
    }

    public void Despawn(GameObject go)
    {
        if (go == null) return;

        var member = go.GetComponent<PoolMember>();
        if (member == null || member.prefabKey == null)
        {
            Destroy(go);
            return;
        }

        if (!_pools.TryGetValue(member.prefabKey, out var stack))
        {
            stack = new Stack<GameObject>(32);
            _pools.Add(member.prefabKey, stack);
        }

        go.SetActive(false);
        stack.Push(go);
    }
}