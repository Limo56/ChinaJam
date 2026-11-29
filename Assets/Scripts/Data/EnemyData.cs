using UnityEngine;

[CreateAssetMenu(menuName = "TD/Enemy")]
public class EnemyData : ScriptableObject
{
    public Enemy prefab;
    public float maxHp = 100f;
    public float speed = 2f;
    public float deckDamage = 10f;
    public float attackInterval = 3f;
    public LootTable loot;
    [Header("Звук")]
    public SoundData deathSound;
}