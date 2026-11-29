using UnityEngine;

[CreateAssetMenu(menuName = "TD/Sound")]
public class SoundData : ScriptableObject
{
    public AudioClip[] clips;                         // если несколько, выбирается случайный
    [Range(0f, 1f)] public float volume = 1f;
    public Vector2 pitchRange = new Vector2(0.95f, 1.05f);

    [Header("Пространство")]
    [Range(0f, 1f)] public float spatialBlend = 1f;   // 0 = обычный звук (интерфейс), 1 = звук из точки мира
    public float minDistance = 3f;
    public float maxDistance = 40f;                   // дальше этого звук даже не запускается

    [Header("Защита от каши")]
    public float cooldown = 0.03f;                    // минимальная пауза между запусками этого звука
    public int maxVoices = 4;                         // сколько копий звука может играть одновременно
}