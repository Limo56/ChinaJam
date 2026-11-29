using System;
using UnityEngine;

[CreateAssetMenu(menuName = "TD/Tower")]
public class TowerData : ScriptableObject
{
    [Serializable]
    public struct EssenceCost
    {
        public EssenceData essence;
        public int amount;
    }

    public float range = 6f;
    public float fireRate = 1f;          // выстрелов в секунду
    public float damage = 10f;
    public TargetingMode targeting = TargetingMode.First;
    public AttackBehavior attack;        // Single / Splash / Chain
    [Header("Префаб башни")]
    public Tower towerPrefab;
    public StatusEffectData[] onHitEffects;
    [Header("Лут")]
    public EssenceData boostedEssence;                 // чей шанс повышает; пусто = никакой
    [Min(1f)] public float lootChanceMultiplier = 1.5f; // 10% -> 15%
    public int upgradeSlots = 5;
    [Header("UI")]
    public string displayName;
    public string describtion;
    public Sprite icon;
    [Header("Стоимость постройки")]
    public EssenceCost[] buildCost;
    [Header("Звук")]
    public SoundData shotSound;       // у каждой башни свой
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

public enum StatType { Damage, FireRate, Range, Area, ChainJumps, LootChance }
public enum ModOp { Add, Mul }             // Mul: 0.2 = +20%
