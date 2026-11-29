using UnityEngine;
using UnityEngine.Pool;

public class Projectile : MonoBehaviour
{
    public ObjectPool<Projectile> Pool { get; set; }

    AttackBehavior attack;
    ImpactContext ctx;
    ProjectileVisual visual;
    float speed, travelled, releaseAt;
    bool arrived;

    void Awake() => visual = GetComponentInChildren<ProjectileVisual>();

    public void Launch(Vector3 from, ImpactContext c, AttackBehavior a, float spd)
    {
        transform.position = from;
        ctx = c; attack = a; speed = spd;
        travelled = 0f;
        arrived = false;

        Vector3 to = ctx.point - from;
        if (to.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(to);

        if (visual != null) visual.OnLaunch(a.tint, a.visualScale);   // позиция уже выставлен
    }

    void Update()
    {
        if (arrived)                                   // ждём, пока дотухнет след
        {
            if (Time.time >= releaseAt) Pool.Release(this);
            return;
        }
        
        if (ctx.TargetValid) ctx.point = ctx.target.AimPosition;

        Vector3 to = ctx.point - transform.position;
        float dist = to.magnitude;
        float step = speed * Time.deltaTime;

        if (dist <= step) { Arrive(); return; }

        Vector3 dir = to / dist;
        transform.position += dir * step;
        transform.rotation = Quaternion.LookRotation(dir);
        travelled += step;

        if (visual != null) visual.Tick(travelled, dist - step, dir);
    }

    void Arrive()
    {
        transform.position = ctx.point;
        attack.OnImpact(ctx);

        arrived = true;
        float linger = visual != null ? visual.LingerTime : 0f;
        if (visual != null) visual.OnArrive();

        if (linger <= 0f) { Pool.Release(this); return; }
        releaseAt = Time.time + linger;
    }
}