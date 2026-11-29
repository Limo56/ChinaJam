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