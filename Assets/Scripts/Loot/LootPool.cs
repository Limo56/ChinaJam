using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;

public static class LootPool
{
    static readonly Dictionary<LootPickup, ObjectPool<LootPickup>> pools = new();
    static Transform root;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset()
    {
        pools.Clear(); root = null;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    static void OnSceneUnloaded(Scene _) { pools.Clear(); root = null; }

    public static LootPickup Spawn(EssenceData essence, Vector3 position)
    {
        var p = GetPool(essence.pickupPrefab).Get();
        p.Init(essence, position);

        // Случайный множитель от 85% до 115% от размера префаба
        float randomMultiplier = Random.Range(0.85f, 1.15f);
        p.transform.localScale = essence.pickupPrefab.transform.localScale * randomMultiplier;

        return p;
    }

    static ObjectPool<LootPickup> GetPool(LootPickup prefab)
    {
        if (pools.TryGetValue(prefab, out var pool)) return pool;
        if (root == null) root = new GameObject("[LootPool]").transform;

        ObjectPool<LootPickup> p = null;
        p = new ObjectPool<LootPickup>(
            () => { var x = Object.Instantiate(prefab, root); x.Pool = p; x.gameObject.SetActive(false); return x; },
            x => x.gameObject.SetActive(true),
            x => x.gameObject.SetActive(false),
            x => { if (x != null) Object.Destroy(x.gameObject); },
            true, 64, 1000);

        pools[prefab] = p;
        return p;
    }
}