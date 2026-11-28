using UnityEngine;

public class AirArcVisual : ProjectileVisual
{
    public Sprite sprite;                           // пусто = процедурная дуга
    [Range(0f, 1f)] public float alpha = 0.55f;
    public int echoes = 2;                          // «эхо» позади
    public float echoGap = 0.3f;
    public float grow = 0.08f;                      // расширение в полёте
    public float pulseSpeed = 14f, pulseAmount = 0.05f;

    Transform content;
    SpriteRenderer[] layers;
    float baseScale = 1f;

    void Awake()
    {
        content = new GameObject("Content").transform;
        content.SetParent(transform, false);

        var s = sprite != null ? sprite : ProceduralSprites.Crescent;
        layers = new SpriteRenderer[1 + echoes];
        for (int i = 0; i < layers.Length; i++)
        {
            layers[i] = MakeSprite(content, "Arc" + i, s, flat: true);
            layers[i].transform.localPosition = new Vector3(0f, 0f, -i * echoGap);
            layers[i].transform.localScale = Vector3.one * (1f - 0.12f * i);
        }
    }

    public override void OnLaunch(Color c, float scale)
    {
        baseScale = scale;
        for (int i = 0; i < layers.Length; i++)
        {
            float a = alpha * (1f - (float)i / layers.Length);
            layers[i].color = new Color(c.r, c.g, c.b, a * c.a);
        }
        content.localScale = Vector3.one * scale;
        content.gameObject.SetActive(true);
    }

    public override void Tick(float travelled, float remaining, Vector3 dir)
    {
        float width = 1f + Mathf.Min(travelled * grow, 0.4f);
        float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        content.localScale = new Vector3(width * pulse, 1f, pulse) * baseScale;
    }

    public override void OnArrive() => content.gameObject.SetActive(false);
}