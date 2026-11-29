using UnityEngine;
using System;
using System.Collections.Generic;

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