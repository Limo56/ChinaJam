using UnityEngine;
using UnityEngine.Pool;

public class Projectile : MonoBehaviour
{
    public ObjectPool<Projectile> Pool { get; set; }

    AttackBehavior attack;
    ImpactContext ctx;
    float speed;

    public void Launch(Vector3 from, ImpactContext c, AttackBehavior a, float spd)
    {
        transform.position = from;
        ctx = c; attack = a; speed = spd;

        // чтобы след не тянулся от прошлой позиции из пула
        foreach (var tr in GetComponentsInChildren<TrailRenderer>()) tr.Clear();
    }

    void Update()
    {
        // самонаведение: пока цель жива, следуем за ней, иначе летим в последнюю точку
        if (ctx.TargetValid) ctx.point = ctx.target.AimPosition;

        Vector3 to = ctx.point - transform.position;
        float step = speed * Time.deltaTime;

        if (to.sqrMagnitude <= step * step) { Arrive(); return; }

        transform.position += to.normalized * step;
        transform.rotation = Quaternion.LookRotation(to);
    }

    void Arrive()
    {
        transform.position = ctx.point;
        attack.OnImpact(ctx);                    // урон наносится здесь
        Pool.Release(this);
    }
}