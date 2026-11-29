using System;
using System.Collections.Generic;
using UnityEngine;

public static class InputMode
{
    static readonly HashSet<object> blockers = new();

    public static bool IsUI => blockers.Count > 0;
    public static event Action<bool> Changed;          // true = режим интерфейса
    

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset() { blockers.Clear(); Changed = null; }

    public static void Block(object owner)
    {
        bool was = IsUI;
        blockers.Add(owner);
        if (!was) Changed?.Invoke(true);
    }

    public static void Unblock(object owner)
    {
        if (!blockers.Remove(owner)) return;
        if (!IsUI) Changed?.Invoke(false);
    }
    public static void ClearAll()
    {
        blockers.Clear();
    }
}