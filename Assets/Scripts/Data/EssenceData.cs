using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "TD/Essence")]
public class EssenceData : ScriptableObject
{
    public string displayName = "Essence";
    public Color color = Color.white;
    public LootPickup pickupPrefab;      // можно один префаб на все виды: цвет красится из color
}
