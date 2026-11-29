using UnityEngine;

public static class LootDropper
{
    public static void Drop(LootTable table, Vector3 position, TowerData killer)
    {
        if (table == null) return;

        foreach (var entry in table.entries)
        {
            int count = RollCount(entry, killer);
            for (int i = 0; i < count; i++)
                LootPool.Spawn(entry.essence, position);
        }
    }

    /// Итоговый шанс записи с учётом убившей башни.
    public static float GetChance(LootTable.Entry e, TowerData killer)
    {
        float c = e.chance;
        if (killer != null && killer.boostedEssence != null && killer.boostedEssence == e.essence)
            c *= killer.lootChanceMultiplier;
        return Mathf.Clamp01(c);
    }

    /// Сколько штук выпало (0, если шанс не сработал).
    public static int RollCount(LootTable.Entry e, TowerData killer)
    {
        if (e.essence == null || e.essence.pickupPrefab == null) return 0;
        float chance = GetChance(e, killer);
        if (chance <= 0f || Random.value > chance) return 0;
        return Random.Range(e.min, e.max + 1);
    }
}