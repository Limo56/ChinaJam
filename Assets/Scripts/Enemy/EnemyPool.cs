using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;

public static class EnemyPool
{
    static readonly Dictionary<Enemy, ObjectPool<Enemy>> pools = new(); // ключ: префаб
    static Transform root;

    // сброс при выключенном Domain Reload и при смене сцены (старые объекты уже уничтожены)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset()
    {
        pools.Clear();
        root = null;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    static void OnSceneUnloaded(Scene _) { pools.Clear(); root = null; }

    /// Достаёт врага из пула и инициализирует его по данным.
    public static Enemy Spawn(EnemyData data, EnemyPath path)
    {
        if (data.prefab == null)
        {
            Debug.LogError($"У EnemyData '{data.name}' не задан prefab");
            return null;
        }

        var enemy = GetPool(data.prefab).Get();
        enemy.Init(data, path);
        return enemy;
    }

    /// Возвращает врага в его пул.
    public static void Release(Enemy enemy)
    {
        if (enemy.Pool != null) enemy.Pool.Release(enemy);
        else Object.Destroy(enemy.gameObject);   // враг создан не через пул
    }

    /// Необязательно: заранее создать врагов, чтобы не было просадок при первом спавне.
    public static void Prewarm(EnemyData data, int count)
    {
        var pool = GetPool(data.prefab);
        var temp = new List<Enemy>(count);
        for (int i = 0; i < count; i++) temp.Add(pool.Get());
        foreach (var e in temp) pool.Release(e);
    }

    static ObjectPool<Enemy> GetPool(Enemy prefab)
    {
        if (pools.TryGetValue(prefab, out var pool)) return pool;

        if (root == null) root = new GameObject("[EnemyPool]").transform;

        ObjectPool<Enemy> p = null;
        p = new ObjectPool<Enemy>(
            createFunc: () =>
            {
                var e = Object.Instantiate(prefab, root);
                e.Pool = p;
                e.gameObject.SetActive(false);
                return e;
            },
            actionOnGet: e => e.gameObject.SetActive(true),
            actionOnRelease: e => e.gameObject.SetActive(false),
            actionOnDestroy: e => { if (e != null) Object.Destroy(e.gameObject); },
            collectionCheck: true,
            defaultCapacity: 32,
            maxSize: 500);

        pools[prefab] = p;
        return p;
    }
}