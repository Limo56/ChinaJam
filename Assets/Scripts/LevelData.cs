using System;
using UnityEngine;

[CreateAssetMenu(menuName = "TD/Level")]
public class LevelData : ScriptableObject
{
    [Serializable]
    public struct SpawnerData
    {
        public string spawnerID;
        public WaveData wave;
    }

    [Serializable]
    public struct RoundWave
    {
        public SpawnerData[] spawners;
        public float delayAfter;
    }

    [Serializable]
    public struct Round
    {
        public RoundWave[] waves;
        public float prepTime;
    }

    public Round[] rounds;

    public float transitionTime = 1f;
}
