using UnityEngine;

[CreateAssetMenu(menuName = "TD/Wave")]
public class WaveData : ScriptableObject
{
    [System.Serializable]
    public struct Group
    {
        public EnemyData enemy;
        public int count;
        public float intervalMin;
        public float intervalMax;
    }

    public Group[] groups;
}
