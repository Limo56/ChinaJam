using UnityEngine;

public class GlowOrbVisual : ProjectileVisual
{
    public float coreSize = 0.35f;
    public float haloSize = 1f;
    public float pulseSpeed = 18f, pulseAmount = 0.15f;
    public float trailTime = 0.2f, trailWidth = 0.25f;

    Transform content;
    SpriteRenderer core, halo;
    TrailRenderer trail;
    Camera cam;
    float scale = 1f;

    public override float LingerTime => trailTime;

    void Awake()
    {
        content = new GameObject("Content").transform;
        content.SetParent(transform, false);
        halo = MakeSprite(content, "Halo", ProceduralSprites.Glow, flat: false);
        core = MakeSprite(content, "Core", ProceduralSprites.Glow, flat: false);
        halo.sortingOrder = -1;

        trail = gameObject.AddComponent<TrailRenderer>();
        trail.sharedMaterial = Mat;                       // без материала след будет розовым
        trail.time = trailTime;
        trail.minVertexDistance = 0.05f;
        trail.alignment = LineAlignment.View;
        trail.numCapVertices = 4;
        trail.widthCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);
    }

    public override void OnLaunch(Color c, float s)
    {
        scale = s;
        core.color = new Color(Mathf.Lerp(c.r, 1f, 0.6f), Mathf.Lerp(c.g, 1f, 0.6f), Mathf.Lerp(c.b, 1f, 0.6f), c.a);
        halo.color = new Color(c.r, c.g, c.b, 0.45f * c.a);
        core.transform.localScale = Vector3.one * coreSize * s;
        halo.transform.localScale = Vector3.one * haloSize * s;

        trail.startColor = new Color(c.r, c.g, c.b, 0.8f * c.a);
        trail.endColor = new Color(c.r, c.g, c.b, 0f);
        trail.widthMultiplier = trailWidth * s;
        trail.Clear();
        trail.emitting = true;
        content.gameObject.SetActive(true);
    }

    public override void Tick(float travelled, float remaining, Vector3 dir)
    {
        float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        halo.transform.localScale = Vector3.one * haloSize * scale * pulse;
    }

    void LateUpdate()
    {
        if (cam == null) cam = Camera.main;
        if (cam != null) content.rotation = cam.transform.rotation;
    }

    public override void OnArrive()
    {
        content.gameObject.SetActive(false);
        trail.emitting = false;                           // след дотухает сам
    }
}