using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class Tower : MonoBehaviour
{
    [SerializeField] public float currentDamage;
    public TowerData data;
    float cooldown;
    Enemy target;
    public Transform firePoint;                      // дуло; если не задано, центр башни
    public Vector3 FirePosition => firePoint ? firePoint.position : transform.position;
    public TowerStats Stats { get; private set; }
    public List<UpgradeData> installed = new();

    void Awake() => Stats = TowerStats.Build(data, installed);

    public bool TryInstall(UpgradeData u)
    {
        if (GameFlow.Phase != GamePhase.Prep || installed.Count >= data.upgradeSlots) return false;
        installed.Add(u);
        Stats = TowerStats.Build(data, installed);
        return true;
    }

    void Update()
    {
        currentDamage = Stats.damage;
        cooldown -= Time.deltaTime;

        // залипание: держим цель, пока жива и в радиусе
        if (!IsValid(target)) {
            target = Targeting.Select(data.targeting, transform.position, data.range, EnemyRegistry.Active);
        }
        if (target != null && cooldown <= 0f)
        {
            data.attack.Execute(this, target);
            cooldown = 1f / data.fireRate;
        }
    }

    bool IsValid(Enemy e) =>
        e != null && e.gameObject.activeInHierarchy && e.Health.Current > 0 &&
        (e.transform.position - transform.position).sqrMagnitude <= data.range * data.range;

#if UNITY_EDITOR
    void OnDrawGizmos()
    {
        if (data == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, data.range);
    }
#endif
}

public class ImpactContext
{
    public TowerData tower;
    public Enemy target;
    public int targetId;
    public Vector3 point;          // точка удара, обновляется в полёте
    public float damage;

    // для молнии
    public int jumpsLeft;
    public HashSet<Enemy> hit;

    public bool TargetValid => target != null && target.SpawnId == targetId;
}