using System;
using UnityEngine;

public static class GameEvents
{
    public static event Action EssencePicked;
    public static event Action AmuletCrafted;
    public static event Action TowerPlaced;
    public static event Action AmuletInstalled;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset() { EssencePicked = AmuletCrafted = TowerPlaced = AmuletInstalled = null; }

    public static void RaiseEssencePicked()  => EssencePicked?.Invoke();
    public static void RaiseAmuletCrafted()  => AmuletCrafted?.Invoke();
    public static void RaiseTowerPlaced()    => TowerPlaced?.Invoke();
    public static void RaiseAmuletInstalled() => AmuletInstalled?.Invoke();
}