using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;

public static class EffectPool
{
    static readonly Dictionary<PooledEffect, ObjectPool<PooledEffect>> pools = new();
    static Transform root;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset()
    {
        pools.Clear(); root = null;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    static void OnSceneUnloaded(Scene _) { pools.Clear(); root = null; }

    public static void Play(PooledEffect prefab, Vector3 position, float radius, Color tint)
        => GetPool(prefab).Get().Play(position, radius, tint);

    static ObjectPool<PooledEffect> GetPool(PooledEffect prefab)
    {
        if (pools.TryGetValue(prefab, out var pool)) return pool;
        if (root == null) root = new GameObject("[EffectPool]").transform;

        ObjectPool<PooledEffect> p = null;
        p = new ObjectPool<PooledEffect>(
            () => { var x = Object.Instantiate(prefab, root); x.Pool = p; x.gameObject.SetActive(false); return x; },
            x => x.gameObject.SetActive(true),
            x => x.gameObject.SetActive(false),
            x => { if (x != null) Object.Destroy(x.gameObject); },
            true, 16, 200);

        pools[prefab] = p;
        return p;
    }
}