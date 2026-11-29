using UnityEngine;
using System.Collections.Generic;

public static class PathRegistry
{
    static readonly Dictionary<string, EnemyPath> paths = new();

    // нужно, если отключён Domain Reload при входе в Play Mode
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset() => paths.Clear();

    public static void Register(EnemyPath p)
    {
        if (paths.ContainsKey(p.id)) Debug.LogWarning($"Дублируется id пути '{p.id}'", p);
        paths[p.id] = p;
    }

    public static void Unregister(EnemyPath p)
    {
        if (paths.TryGetValue(p.id, out var cur) && cur == p) paths.Remove(p.id);
    }

    public static EnemyPath Get(string id)
    {
        if (paths.TryGetValue(id, out var p)) return p;
        Debug.LogError($"Путь '{id}' не найден в сцене");
        return null;
    }
}
