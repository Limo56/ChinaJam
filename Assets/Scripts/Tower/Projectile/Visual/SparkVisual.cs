using UnityEngine;

public class SparkVisual : ProjectileVisual
{
    [Header("Зигзаг")]
    public float amplitude = 0.25f;        // отклонение в стороны
    public float wavelength = 1f;          // длина одного зигзага
    public float easeDistance = 0.8f;      // у башни и у цели зигзаг затухает

    [Header("След")]
    public float trailTime = 0.25f;
    public float pointSpacing = 0.08f;
    public float trailWidth = 0.14f;

    const int MaxPoints = 96;

    Transform content;
    SpriteRenderer core, halo;
    LineRenderer line;
    Camera cam;

    readonly Vector3[] pts = new Vector3[MaxPoints + 1];   // +1 под «голову»
    readonly float[] born = new float[MaxPoints];
    int count;
    float phase, nextEmit, lastTravelled, scale = 1f;
    Vector3 lastBase;
    bool flying;

    public override float LingerTime => trailTime;

    void Awake()
    {
        content = new GameObject("Content").transform;
        content.SetParent(transform, false);
        halo = MakeSprite(content, "Halo", ProceduralSprites.Glow, flat: false);
        core = MakeSprite(content, "Core", ProceduralSprites.Glow, flat: false);
        halo.sortingOrder = -1;

        var lineGo = new GameObject("Trail");
        lineGo.transform.SetParent(transform, false);
        line = lineGo.AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.sharedMaterial = Mat;
        line.alignment = LineAlignment.View;
        line.numCapVertices = 2;
        line.numCornerVertices = 2;
        line.widthCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);   // хвост тонкий, голова толще
        line.positionCount = 0;
    }

    public override void OnLaunch(Color c, float s)
    {
        scale = s;
        count = 0;
        phase = Random.value * 2f;
        nextEmit = 0f;
        lastTravelled = 0f;
        lastBase = transform.position;
        flying = true;

        content.localPosition = Vector3.zero;
        core.color = new Color(1f, 1f, 1f, c.a);
        halo.color = new Color(c.r, c.g, c.b, 0.6f * c.a);
        halo.transform.localScale = Vector3.one * 0.7f * s;
        core.transform.localScale = Vector3.one * 0.22f * s;

        line.startColor = new Color(c.r, c.g, c.b, 0f);
        line.endColor = new Color(c.r, c.g, c.b, c.a);
        line.widthMultiplier = trailWidth * s;
        line.positionCount = 0;
        content.gameObject.SetActive(true);
    }

    public override void Tick(float travelled, float remaining, Vector3 dir)
    {
        Vector3 root = transform.position;
        Vector3 side = transform.right;                    // поворот корня = LookRotation(dir)

        content.localPosition = new Vector3(Zig(travelled, remaining), 0f, 0f);
        core.transform.localScale = Vector3.one * 0.22f * scale * Random.Range(0.8f, 1.2f);   // потрескивание

        // добавляем точки следа строго через равные расстояния
        while (nextEmit <= travelled)
        {
            float t = Mathf.InverseLerp(lastTravelled, travelled, nextEmit);
            Vector3 basePos = Vector3.Lerp(lastBase, root, t);
            float rem = remaining + (travelled - nextEmit);
            AddPoint(basePos + side * Zig(nextEmit, rem));
            nextEmit += pointSpacing;
        }
        lastBase = root;
        lastTravelled = travelled;
    }

    public override void OnArrive()
    {
        AddPoint(transform.position);                      // след замыкается ровно в цели
        flying = false;
        content.gameObject.SetActive(false);
    }

    void LateUpdate()
    {
        if (cam == null) cam = Camera.main;
        if (cam != null) content.rotation = cam.transform.rotation;

        int old = 0;
        while (old < count && Time.time - born[old] > trailTime) old++;
        if (old > 0) Drop(old);

        int n = count;
        if (flying) pts[n++] = content.position;           // «голова» — текущая позиция ядра
        line.positionCount = n;
        if (n > 0) line.SetPositions(pts);
    }

    float Zig(float travelled, float remaining)
    {
        float env = Mathf.Clamp01(travelled / easeDistance) * Mathf.Clamp01(remaining / easeDistance);
        float tri = Mathf.PingPong(travelled / (wavelength * 0.5f) + phase, 1f) * 2f - 1f;
        return tri * amplitude * scale * env;
    }

    void AddPoint(Vector3 p)
    {
        if (count == MaxPoints) Drop(1);
        pts[count] = p;
        born[count] = Time.time;
        count++;
    }

    void Drop(int n)
    {
        count -= n;
        System.Array.Copy(pts, n, pts, 0, count);
        System.Array.Copy(born, n, born, 0, count);
    }
}