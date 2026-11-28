using System;
using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(Collider))]
public class LootPickup : MonoBehaviour
{
    /// Подписывается инвентарь игрока (когда появится).
    public static event Action<EssenceData> OnCollected;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => OnCollected = null;

    public ObjectPool<LootPickup> Pool { get; set; }
    public EssenceData Essence { get; private set; }

    [Header("Падение")]
    public float scatterRadius = 1.2f;
    public float flightTime = 0.5f;
    public float arcHeight = 1f;
    public float restHeight = 0.3f;              // высота центра над землёй
    public LayerMask groundMask = ~0;            // лучше выставить слой земли

    [Header("Покой")]
    public float bobHeight = 0.08f;
    public float bobSpeed = 2f;
    public float spinSpeed = 90f;

    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");   // URP
    static readonly int ColorId = Shader.PropertyToID("_Color");           // Built-in
    static MaterialPropertyBlock block;

    Renderer[] renderers;
    Collider col;
    Vector3 start, end;
    float t, phase;
    bool landed, active;

    void Awake()
    {
        col = GetComponent<Collider>();
        col.isTrigger = true;
        renderers = GetComponentsInChildren<Renderer>();
    }

    public void Init(EssenceData essence, Vector3 origin)
    {
        Essence = essence;
        active = true;
        landed = false;
        t = 0f;
        phase = UnityEngine.Random.value * 10f;
        col.enabled = false;

        ApplyColor(essence.color);

        Vector2 r = UnityEngine.Random.insideUnitCircle * scatterRadius;
        Vector3 target = origin + new Vector3(r.x, 0f, r.y);
        target.y = FindGroundY(target, origin.y) + restHeight;

        start = origin;
        end = target;
        transform.position = origin;
        transform.rotation = Quaternion.identity;

        foreach (var tr in GetComponentsInChildren<TrailRenderer>()) tr.Clear();
    }

    float FindGroundY(Vector3 p, float fallback)
    {
        if (Physics.Raycast(p + Vector3.up * 3f, Vector3.down, out var hit, 30f, groundMask, QueryTriggerInteraction.Ignore))
            return hit.point.y;
        return fallback;
    }

    void ApplyColor(Color c)
    {
        block ??= new MaterialPropertyBlock();
        foreach (var rend in renderers)
        {
            rend.GetPropertyBlock(block);
            block.SetColor(BaseColorId, c);
            block.SetColor(ColorId, c);
            rend.SetPropertyBlock(block);
        }
    }

    void Update()
    {
        if (!landed)
        {
            t += Time.deltaTime / flightTime;
            float k = Mathf.Clamp01(t);
            Vector3 p = Vector3.Lerp(start, end, k);
            p.y += Mathf.Sin(k * Mathf.PI) * arcHeight;
            transform.position = p;

            if (k >= 1f) { landed = true; col.enabled = true; }
            return;
        }

        var pos = end;
        pos.y += Mathf.Sin((Time.time + phase) * bobSpeed) * bobHeight;
        transform.position = pos;
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
    }

    /// Точка контакта с будущим подбором: вызывается игроком.
    public void Collect()
    {
        if (!active) return;                 // защита от двойного подбора в один кадр
        active = false;
        OnCollected?.Invoke(Essence);
        Pool.Release(this);
    }

    // временная заглушка, пока нет системы игрока
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) Collect();
    }
}