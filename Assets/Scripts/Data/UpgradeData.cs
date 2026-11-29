using UnityEngine;
using System;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "TD/Upgrade")]
public class UpgradeData : ScriptableObject
{
    [Serializable] public struct Mod { public StatType stat; public ModOp op; public float value; }
    [Serializable] public struct essCost { public EssenceData essence; public int amount; }

    public string displayName = "Amulet";
    public string describtion = "Sm";
    public Sprite icon;
    [SerializeField] public List<Mod> mods;
    [SerializeField] public List<essCost> cost;
    public StatusEffectData addEffect;
}