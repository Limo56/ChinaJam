using UnityEngine;
using System.Collections.Generic;

public abstract class AttackBehavior : ScriptableObject
{
    [Header("Снаряд")]
    public Projectile projectilePrefab;
    public float projectileSpeed = 12f;
    [Header("Визуал")]
    public Color tint = Color.white;
    public float visualScale = 1f;
    public PooledEffect impactPrefab;

    public void Execute(Tower tower, Enemy target)
    {
        var ctx = new ImpactContext
        {
            tower = tower.data,
            target = target,
            targetId = target.SpawnId,
            point = target.AimPosition,
            damage = tower.data.damage
        };
        Prepare(ctx);
        Fire(tower.FirePosition, ctx, projectileSpeed);
    }

    protected virtual void Prepare(ImpactContext ctx) { }

    protected void Fire(Vector3 from, ImpactContext ctx, float speed)
    {
        if (projectilePrefab == null) { OnImpact(ctx); return; }
        ProjectilePool.Spawn(projectilePrefab, from, ctx, this, speed);
    }

    protected void PlayImpact(Vector3 point, float radius)
    {
        if (impactPrefab != null) EffectPool.Play(impactPrefab, point, radius, tint);
    }

    /// Вызывается, когда снаряд долетел.
    public abstract void OnImpact(ImpactContext ctx);

    protected static void Hit(TowerData t, Enemy e, float dmg)
    {
        e.Health.TakeDamage(new DamageInfo { amount = dmg, source = t });
        if (e == null) return;
        //foreach (var fx in t.onHitEffects) e.Status.Apply(fx);
    }
    
}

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