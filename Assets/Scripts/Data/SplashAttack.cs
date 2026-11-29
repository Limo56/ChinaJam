using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "TD/Attack/Splash")]
public class SplashAttack : AttackBehavior
{
    public float radius = 2.5f;

    public override void OnImpact(ImpactContext ctx)
    {
        PlayImpact(ctx.point, radius);
        float r2 = radius * radius;
        foreach (var e in EnemyRegistry.Snapshot())
            if ((e.transform.position - ctx.point).sqrMagnitude <= r2)
                Hit(ctx.tower, e, ctx.damage);
    }
}