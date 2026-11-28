using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class PathFollower : MonoBehaviour
{
    [Header("Разброс по дороге")]
    [Range(0f, 1f)] public float laneSpread = 1f;     // какую долю ширины дороги занимает враг
    public float wobbleAmplitude = 0.3f;              // амплитуда виляния, ед.
    public float wobbleFrequency = 0.15f;             // как часто виляет (на единицу пути)
    public float turnSmoothing = 10f;                 // сглаживание поворота на углах пути

    EnemyPath path; float baseSpeed;
    public float Progress { get; private set; }   // пройденная дистанция

    float laneOffset, halfRange, noiseSeed;
    Vector3 smoothDir;

    public void Init(EnemyPath p, float speed) { 
        path = p; baseSpeed = speed; Progress = 0; 
        transform.position = path.GetPoint(0f, out var dir);

        halfRange = path.HalfWidth * laneSpread;
        laneOffset = Random.Range(-halfRange, halfRange);   // своя полоса
        noiseSeed = Random.value * 100f;                    // свой «характер» виляния
    }
    
    void Update()
    {
        float speed = baseSpeed; // * GetComponent<StatusEffectController>().SpeedMultiplier;
        Progress += speed * Time.deltaTime;

        if (Progress >= path.Length) { GetComponent<Enemy>().ReachedEnd(); return; }
        Place(Time.deltaTime);
        //transform.position = path.GetPoint(Progress, out var dir);
    }
    void Place(float dt, bool snap = false)
    {
        Vector3 center = path.GetPoint(Progress, out var dir);

        // направление сглаживаем, иначе на углах смещение «прыгает»
        smoothDir = snap ? dir : Vector3.Slerp(smoothDir, dir, 1f - Mathf.Exp(-turnSmoothing * dt));

        Vector3 side = Vector3.Cross(Vector3.up, smoothDir).normalized;
        float wobble = (Mathf.PerlinNoise(noiseSeed, Progress * wobbleFrequency) * 2f - 1f) * wobbleAmplitude;
        float offset = Mathf.Clamp(laneOffset + wobble, -halfRange, halfRange);

        transform.position = center + side * offset;
        if (smoothDir.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(smoothDir, Vector3.up);
    }
}