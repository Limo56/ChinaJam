using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public static class EnemyRegistry
{
    static readonly List<Enemy> active = new();
    static readonly List<Enemy> snapshot = new();
    public static IReadOnlyList<Enemy> Active => active;
    public static void Add(Enemy e) => active.Add(e);
    public static void Remove(Enemy e) => active.Remove(e);
    public static List<Enemy> Snapshot() { snapshot.Clear(); snapshot.AddRange(active); return snapshot; }
}

public class WaveSpawner : MonoBehaviour
{
    [SerializeField] private string spawnerID;

    public string SpawnerID => spawnerID;
    public WaveData[] waves;
    public EnemyPath path;
    private void Awake()
    {
        if (path == null)
        {
            path = GetComponentInParent<EnemyPath>();
        }

        if (path == null)
        {
            Debug.LogWarning($"EnemyPath не найден в родителях объекта {gameObject.name}!", this);
        }
    }
    // IEnumerator Start()
    // {
    //     foreach (var wave in waves)
    //     {
    //         foreach (var g in wave.groups)
    //             for (int i = 0; i < g.count; i++)
    //             {
    //                 EnemyPool.Spawn(g.enemy, path);
    //                 yield return new WaitForSeconds(g.interval);
    //             }
    //         yield return new WaitForSeconds(wave.delayAfter);
    //     }
    // }
    public IEnumerator RunWave(WaveData wave)
    {
        foreach (var g in wave.groups)
            for (int i = 0; i < g.count; i++)
            {
                Debug.Log(path.name + " " + i + " ");
                EnemyPool.Spawn(g.enemy, path);
                yield return new WaitForSeconds(g.interval);
            }
    }
}
