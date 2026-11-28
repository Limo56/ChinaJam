using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;

public static class ProjectilePool
{
    static readonly Dictionary<Projectile, ObjectPool<Projectile>> pools = new();
    static Transform root;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset()
    {
        pools.Clear(); root = null;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    static void OnSceneUnloaded(Scene _) { pools.Clear(); root = null; }

    public static void Spawn(Projectile prefab, Vector3 from, ImpactContext ctx, AttackBehavior attack, float speed)
    {
        var p = GetPool(prefab).Get();
        p.Launch(from, ctx, attack, speed);
    }

    static ObjectPool<Projectile> GetPool(Projectile prefab)
    {
        if (pools.TryGetValue(prefab, out var pool)) return pool;
        if (root == null) root = new GameObject("[ProjectilePool]").transform;

        ObjectPool<Projectile> p = null;
        p = new ObjectPool<Projectile>(
            () => { var x = Object.Instantiate(prefab, root); x.Pool = p; x.gameObject.SetActive(false); return x; },
            x => x.gameObject.SetActive(true),
            x => x.gameObject.SetActive(false),
            x => { if (x != null) Object.Destroy(x.gameObject); },
            true, 32, 300);

        pools[prefab] = p;
        return p;
    }
}