using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu(menuName = "TD/Tower")]
public class TowerData : ScriptableObject
{
    public float range = 6f;
    public float fireRate = 1f;          // выстрелов в секунду
    public float damage = 10f;
    public TargetingMode targeting = TargetingMode.First;
    public AttackBehavior attack;        // Single / Splash / Chain
    public StatusEffectData[] onHitEffects;
    [Header("Лут")]
    public EssenceData boostedEssence;                 // чей шанс повышает; пусто = никакой
    [Min(1f)] public float lootChanceMultiplier = 1.5f; // 10% -> 15%
    public int upgradeSlots = 99;
}

[CreateAssetMenu(menuName = "TD/Enemy")]
public class EnemyData : ScriptableObject
{
    public Enemy prefab;
    public float maxHp = 100f;
    public float speed = 2f;
    public float deckDamage = 10f;
    public float attackInterval = 3f;
    public LootTable loot;
}

public enum StatusType { Burn, Freeze, Stun }

[CreateAssetMenu(menuName = "TD/StatusEffect")]
public class StatusEffectData : ScriptableObject
{
    public StatusType type;
    public float duration = 3f;
    public float tickInterval = 0.5f;    // для горения
    public float damagePerTick = 3f;
    [Range(0f, 1f)] public float speedMultiplier = 1f; // заморозка: 0.5, стан: 0
}

[CreateAssetMenu(menuName = "TD/Wave")]
public class WaveData : ScriptableObject
{
    [System.Serializable] public struct Group { 
        public EnemyData enemy; 
        public int count; 
        public float intervalMin;
        public float intervalMax;
    }
    public Group[] groups;
}

[CreateAssetMenu(menuName = "TD/Essence")]
public class EssenceData : ScriptableObject
{
    public string displayName = "Essence";
    public Color color = Color.white;
    public LootPickup pickupPrefab;      // можно один префаб на все виды: цвет красится из color
}

public enum StatType { Damage, FireRate, Range, Area, ChainJumps, LootChance }
public enum ModOp { Add, Mul }             // Mul: 0.2 = +20%

[CreateAssetMenu(menuName = "TD/Upgrade")]
public class UpgradeData : ScriptableObject
{
    [Serializable] public struct Mod { public StatType stat; public ModOp op; public float value; }
    [Serializable] public struct essCost { public EssenceData essence; public int amount; }

    public string displayName = "Amulet";
    public Sprite icon;
    [SerializeField] public List<Mod> mods;
    [SerializeField] public List<essCost> cost;
    public StatusEffectData addEffect;
}