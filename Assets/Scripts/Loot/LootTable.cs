using System;
using UnityEngine;

[CreateAssetMenu(menuName = "TD/LootTable")]
public class LootTable : ScriptableObject
{
    [Serializable]
    public struct Entry
    {
        public EssenceData essence;
        [Range(0f, 1f)] public float chance;     // базовый шанс (без бонуса башни)
        [Min(1)] public int min;
        [Min(1)] public int max;                 // сколько штук выпадет, если шанс сработал
    }

    public Entry[] entries;

    void OnValidate()
    {
        if (entries == null) return;
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].min < 1) entries[i].min = 1;
            if (entries[i].max < entries[i].min) entries[i].max = entries[i].min;
        }
    }
}