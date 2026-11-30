using System.IO;
using UnityEngine;
using UnityEngine.Pool;

public struct DamageInfo
{
    public float amount;
    public TowerData source;
    public StatusEffectData[] effects;
}

[RequireComponent(typeof(Health), typeof(PathFollower))]
public class Enemy : MonoBehaviour
{
    public EnemyData data;
    public Health Health { get; private set; }
    public PathFollower Mover { get; private set; }
    public ObjectPool<Enemy> Pool { get; set; }
    // public StatusEffectController Status { get; private set; }
    enum State { Walking, AttackingDeck }
    State state;
    float attackTimer;

    public Transform aimPoint;
    public int SpawnId { get; private set; }
    public Vector3 AimPosition => aimPoint ? aimPoint.position : transform.position;

    void Awake()
    {
        Health = GetComponent<Health>();
        Mover = GetComponent<PathFollower>();
        // Status = GetComponent<StatusEffectController>();
    }

    public void Init(EnemyData d, EnemyPath path)
    {
        SpawnId++;
        data = d;
        
        state = State.Walking;
        attackTimer = 0f;

        Health.Init(d.maxHp);
        Mover.Init(path, d.speed);
    //     Status.Clear();

        Health.OnDied -= OnDied;
        Health.OnDied += OnDied;
        EnemyRegistry.Add(this);
    }

    void Update()
    {
        if (state != State.AttackingDeck) return;

        // стан (множитель 0) останавливает и атаку, заморозка замедляет её
        attackTimer += Time.deltaTime;// * Status.SpeedMultiplier;
        if (attackTimer >= data.attackInterval)
        {
            attackTimer = 0f;
            ObservationDeck.Instance.Health.TakeDamage(new DamageInfo { amount = data.deckDamage });
        }
    }

    void OnDied()
    {
        Debug.Log("Death");
        LootDropper.Drop(data.loot, transform.position, Health.Killer);
        Despawn();
    }

    public void ReachedEnd()
    {
        // EnemyPool.Release(this);
        state = State.AttackingDeck;
    }

    public void Despawn()
    {
        Health.OnDied -= OnDied;

        EnemyRegistry.Remove(this);
        EnemyPool.Release(this);
    }
}
