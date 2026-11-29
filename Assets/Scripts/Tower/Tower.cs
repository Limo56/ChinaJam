using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using System;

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

    
    [Header("Icons")]
    [SerializeField] WorldSprite iconPrefab;          // префаб: SpriteRenderer + WorldSprite
    [SerializeField] List<Transform> point;           // дочерние точки слотов (как было)
    readonly List<WorldSprite> icons = new();         // созданные иконки по слотам

    public bool CanInstall(out string reason)
    {
        if (GameFlow.Phase != GamePhase.Prep)
        {
            reason = "Улучшать башни можно только между боями";
            return false;
        }
        if (installed.Count >= data.upgradeSlots)
        {
            reason = "Все слоты амулетов заняты";
            return false;
        }
        reason = null;
        return true;
    }

    public bool TryInstall(UpgradeData u)
    {
        if (!CanInstall(out _)) return false;

        installed.Add(u);
        Stats = TowerStats.Build(data, installed);
        ShowIcon(u, installed.Count - 1);
        GameEvents.RaiseAmuletInstalled();
        return true;
    }

    void ShowIcon(UpgradeData u, int slot)
    {
        if (u.icon == null)       { Debug.LogWarning($"[{name}] у улучшателя '{u.name}' не задан icon", u); return; }
        if (iconPrefab == null)   { Debug.LogWarning($"[{name}] не задан iconPrefab", this); return; }
        if (slot >= point.Count)  { Debug.LogWarning($"[{name}] для слота {slot} нет точки (точек: {point.Count})", this); return; }

        while (icons.Count <= slot) icons.Add(null);
        if (icons[slot] == null)
            icons[slot] = Instantiate(iconPrefab, point[slot]);     // ребёнок точки: уничтожится вместе с башней

        icons[slot].Show(u.icon, point[slot].position);
    }

    void Update()
    {
        if (Stats == null)
            Stats = TowerStats.Build(data, installed);

        //currentDamage = Stats.damage;
        cooldown -= Time.deltaTime;

        // залипание: держим цель, пока жива и в радиусе
        if (!IsValid(target)) {
            target = Targeting.Select(data.targeting, transform.position, data.range, EnemyRegistry.Active);
        }
        if (target != null && cooldown <= 0f && Stats.fireRate > 0f)
        {
            data.attack.Execute(this, target);
            AudioManager.PlaySfx(data.shotSound, FirePosition);
            cooldown = 1f / Stats.fireRate;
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