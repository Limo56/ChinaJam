using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "TD/Attack/Chain")]
public class ChainAttack : AttackBehavior
{
    public int maxJumps = 4;
    public float jumpRadius = 3f;
    [Range(0.1f, 1f)] public float falloff = 0.8f;
    public float jumpSpeed = 40f;                // между целями «молния» летит быстро

    protected override void Prepare(ImpactContext ctx)
    {
        ctx.jumpsLeft = maxJumps;
        ctx.hit = new HashSet<Enemy>();
    }

    public override void OnImpact(ImpactContext ctx)
    {
        if (!ctx.TargetValid) return;            // цепь оборвалась

        ctx.hit.Add(ctx.target);
        Hit(ctx.tower, ctx.target, ctx.damage);
        PlayImpact(ctx.point, 0.3f);

        if (ctx.jumpsLeft <= 0) return;

        Enemy next = NearestNotHit(ctx.point, ctx.hit);
        if (next == null) return;

        // следующий прыжок — новый снаряд от текущей цели к следующей
        var nextCtx = new ImpactContext
        {
            tower = ctx.tower,
            target = next,
            targetId = next.SpawnId,
            point = next.AimPosition,
            damage = ctx.damage * falloff,
            jumpsLeft = ctx.jumpsLeft - 1,
            hit = ctx.hit
        };
        Fire(ctx.point, nextCtx, jumpSpeed);
    }

    Enemy NearestNotHit(Vector3 from, HashSet<Enemy> hit)
    {
        Enemy best = null; float bestD = jumpRadius * jumpRadius;
        foreach (var e in EnemyRegistry.Snapshot())
        {
            if (hit.Contains(e)) continue;
            float d = (e.transform.position - from).sqrMagnitude;
            if (d < bestD) { bestD = d; best = e; }
        }
        return best;
    }
}