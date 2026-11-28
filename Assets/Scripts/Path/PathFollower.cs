using System;
using UnityEngine;

// public class PathFollower : MonoBehaviour
// {
//     public event Action OnReachedEnd;

//     public float Progress { get; private set; }       // пройденная дистанция
//     public float NormalizedProgress => path != null ? Progress / path.Length : 0f;

//     EnemyPath path;
//     float baseSpeed;
//     public bool finished;
//     //StatusEffectController status;                    // может отсутствовать (на ранних шагах)

//     //void Awake() => TryGetComponent(out status);

//     public void Init(EnemyPath p, float speed)
//     {
//         path = p;
//         baseSpeed = speed;
//         Progress = 0f;
//         finished = false;
//         Place();
//     }

//     void Update()
//     {
//         if (path == null || finished) return;

//         //float mult = status != null ? status.SpeedMultiplier : 1f;
//         //Progress += baseSpeed * mult * Time.deltaTime;

//         if (Progress >= path.Length)
//         {
//             Progress = path.Length;
//             Place();
//             finished = true;
//             OnReachedEnd?.Invoke();
//             return;
//         }
//         Place();
//     }

//     void Place()
//     {
//         transform.position = path.GetPoint(Progress, out var dir);
//         if (dir.sqrMagnitude > 0.0001f)
//             transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
//     }
// }

public class PathFollower : MonoBehaviour
{
    EnemyPath path; float baseSpeed;
    public float Progress { get; private set; }   // пройденная дистанция

    public void Init(EnemyPath p, float speed) { 
        path = p; baseSpeed = speed; Progress = 0; }

    void Update()
    {
        float speed = baseSpeed; // * GetComponent<StatusEffectController>().SpeedMultiplier;
        Progress += speed * Time.deltaTime;
        if (Progress >= path.Length) { GetComponent<Enemy>().ReachedEnd(); return; }
        transform.position = path.GetPoint(Progress, out var dir);
    }
}