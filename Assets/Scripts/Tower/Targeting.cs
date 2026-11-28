using UnityEngine;
using System.Collections.Generic;

public enum TargetingMode { First, Closest, Strongest, Last }

public static class Targeting
{
    public static Enemy Select(TargetingMode mode, Vector3 pos, float range, IReadOnlyList<Enemy> enemies)
    {
        Enemy best = null; float bestScore = float.NegativeInfinity;
        float r2 = range * range;
        foreach (var e in enemies)
        {
            float d2 = (e.transform.position - pos).sqrMagnitude;
            if (d2 > r2) continue;
            float score = mode switch
            {
                TargetingMode.First     => e.Mover.Progress,
                TargetingMode.Last      => -e.Mover.Progress,
                TargetingMode.Closest   => -d2,
                TargetingMode.Strongest => e.Health.Current,
                _ => 0
            };
            if (score > bestScore) { bestScore = score; best = e; }
        }
        return best;
    }
}
