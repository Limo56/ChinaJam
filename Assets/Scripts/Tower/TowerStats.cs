using UnityEngine;
using System;
using System.Collections.Generic;

public enum StatType { Damage, FireRate, Range, Area, ChainJumps, LootChance }
public enum ModOp { Add, Mul }             // Mul: 0.2 = +20%

[CreateAssetMenu(menuName = "TD/Upgrade")]
public class UpgradeData : ScriptableObject
{
    [Serializable] public struct Mod { public StatType stat; public ModOp op; public float value; }

    public string displayName;
    public Sprite icon;
    public Mod[] mods;
    public StatusEffectData addEffect;     // необязательно: башня начинает накладывать статус
    public EssenceData boostEssence;       // необязательно: башня усиливает шанс этой эссенции
}

public class TowerStats
{
    public float damage, fireRate, range, area, lootMult;
    public int extraJumps;
    public StatusEffectData[] effects;
    public EssenceData boostedEssence;

    public static TowerStats Build(TowerData d, IReadOnlyList<UpgradeData> ups)
    {
        int n = Enum.GetValues(typeof(StatType)).Length;
        var add = new float[n]; var mul = new float[n];
        var fx = new List<StatusEffectData>(d.onHitEffects);
        var boost = d.boostedEssence;

        foreach (var u in ups)
        {
            foreach (var m in u.mods)
                if (m.op == ModOp.Add) add[(int)m.stat] += m.value; else mul[(int)m.stat] += m.value;
            if (u.addEffect != null && !fx.Contains(u.addEffect)) fx.Add(u.addEffect);
            if (u.boostEssence != null) boost = u.boostEssence;
        }

        float F(StatType s, float b) => (b + add[(int)s]) * (1f + mul[(int)s]);

        return new TowerStats
        {
            damage = F(StatType.Damage, d.damage),
            fireRate = F(StatType.FireRate, d.fireRate),
            range = F(StatType.Range, d.range),
            area = F(StatType.Area, 1f),
            lootMult = F(StatType.LootChance, d.lootChanceMultiplier),
            extraJumps = Mathf.RoundToInt(add[(int)StatType.ChainJumps]),
            effects = fx.ToArray(),
            boostedEssence = boost
        };
    }
}