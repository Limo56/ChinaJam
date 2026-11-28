using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "TD/Attack/Single")]
public class SingleAttack : AttackBehavior
{
    public override void OnImpact(ImpactContext ctx)
    {
        if (ctx.TargetValid){
            Hit(ctx.tower, ctx.target, ctx.damage);
            PlayImpact(ctx.point, 0.35f * visualScale);
        }
    }
}