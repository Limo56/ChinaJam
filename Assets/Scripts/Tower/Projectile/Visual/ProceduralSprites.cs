using UnityEngine;

public static class ProceduralSprites
{
    public const float RingRadius = 0.85f;     // радиус кольца в долях половины спрайта
    const int Size = 128;

    static Sprite glow, ring, crescent;
    static Material defaultMat;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset() { glow = ring = crescent = null; defaultMat = null; }

    public static Sprite Glow
    {
        get
        {
            if (glow == null) glow = Make(p => Mathf.Pow(Mathf.Clamp01(1f - p.magnitude), 2.2f));
            return glow;
        }
    }

    public static Sprite Ring
    {
        get
        {
            if (ring == null) ring = Make(p =>
            {
                float x = (p.magnitude - RingRadius) / 0.06f;
                return Mathf.Exp(-x * x);
            });
            return ring;
        }
    }

    /// Полумесяц выпуклой стороной к +Y (вперёд), рога отведены назад.
    public static Sprite Crescent
    {
        get
        {
            if (crescent == null) crescent = Make(p =>
            {
                float inA = Mathf.Clamp01((0.95f - p.magnitude) / 0.06f);
                float outB = Mathf.Clamp01((Vector2.Distance(p, new Vector2(0f, -0.45f)) - 0.85f) / 0.06f);
                float front = Mathf.Lerp(0.35f, 1f, (p.y + 1f) * 0.5f);   // передняя кромка ярче
                return inA * outB * front;
            });
            return crescent;
        }
    }

    /// Стандартный материал спрайтов: работает и для LineRenderer/TrailRenderer, без Shader.Find.
    public static Material DefaultMaterial
    {
        get
        {
            if (defaultMat == null)
            {
                var go = new GameObject("tmp");
                defaultMat = go.AddComponent<SpriteRenderer>().sharedMaterial;
                Object.Destroy(go);
            }
            return defaultMat;
        }
    }

    static Sprite Make(System.Func<Vector2, float> alphaAt)
    {
        var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };
        var px = new Color[Size * Size];
        for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
            {
                var p = new Vector2((x + 0.5f) / Size * 2f - 1f, (y + 0.5f) / Size * 2f - 1f);
                px[y * Size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(alphaAt(p)));
            }
        tex.SetPixels(px);
        tex.Apply(false, true);
        return Sprite.Create(tex, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), Size);   // 1 юнит в поперечнике
    }
}