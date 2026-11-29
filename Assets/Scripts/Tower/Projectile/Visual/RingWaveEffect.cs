using UnityEngine;
using UnityEngine.Pool;

public abstract class PooledEffect : MonoBehaviour
{
    public ObjectPool<PooledEffect> Pool { get; set; }
    public abstract void Play(Vector3 position, float radius, Color tint);
    protected void Finish() => Pool.Release(this);
}

public class RingWaveEffect : PooledEffect
{
    public float duration = 0.45f;
    public bool showFlash = true;
    public LayerMask groundMask = ~0;           // слой земли: кольцо ложится на поверхность
    public ParticleSystem particles;            // необязательно: искры/дым поверх колец
    public Material material;                   // необязательно: аддитивный

    SpriteRenderer ring, flash;
    float t, ringScale, flashScale;
    Color tint;

    void Awake()
    {
        ring = Make("Ring", ProceduralSprites.Ring);
        flash = Make("Flash", ProceduralSprites.Glow);
    }

    SpriteRenderer Make(string n, Sprite s)
    {
        var go = new GameObject(n);
        go.transform.SetParent(transform, false);
        go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);    // лежит на земле
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s;
        if (material != null) sr.sharedMaterial = material;
        return sr;
    }

    public override void Play(Vector3 pos, float radius, Color c)
    {
        if (Physics.Raycast(pos + Vector3.up * 2f, Vector3.down, out var hit, 20f, groundMask, QueryTriggerInteraction.Ignore))
            pos.y = hit.point.y + 0.05f;
        transform.position = pos;

        tint = c;
        t = 0f;
        ringScale = 2f * radius / ProceduralSprites.RingRadius;     // середина кольца ровно на радиусе
        flashScale = radius * 1.6f;
        flash.gameObject.SetActive(showFlash);

        if (particles != null) { particles.Clear(); particles.Play(); }
        Apply(0f);
    }

    void Update()
    {
        t += Time.deltaTime;
        float k = t / duration;
        if (k >= 1f) { Finish(); return; }
        Apply(k);
    }

    void Apply(float k)
    {
        float ease = 1f - (1f - k) * (1f - k) * (1f - k);           // быстрый старт, мягкое замедление

        ring.transform.localScale = Vector3.one * Mathf.Max(ringScale * ease, 0.01f);
        ring.color = new Color(tint.r, tint.g, tint.b, tint.a * Mathf.Pow(1f - k, 1.5f));

        flash.transform.localScale = Vector3.one * flashScale * (0.5f + 0.5f * ease);
        flash.color = new Color(1f, 1f, 1f, tint.a * Mathf.Clamp01(1f - k * 4f) * 0.8f);
    }
}