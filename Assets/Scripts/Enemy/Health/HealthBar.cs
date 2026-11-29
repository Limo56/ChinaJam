using UnityEngine;

[DefaultExecutionOrder(1000)]
[DisallowMultipleComponent]
public class HealthBar : MonoBehaviour
{
    [Header("Размер")]
    public float width = 1.2f;
    public float thickness = 0.14f;
    public float border = 0.02f;

    [Header("Положение")]
    public bool autoHeight = true;
    public float offsetY = 0.3f;

    [Header("Цвета")]
    public Color backgroundColor = new Color(0f, 0f, 0f, 0.7f);
    public Color fullColor = new Color(0.25f, 0.85f, 0.3f);
    public Color lowColor = new Color(0.9f, 0.2f, 0.15f);

    [Header("Поведение")]
    public bool hideWhenFull = false;
    public float smoothSpeed = 2f;
    public int sortingOrder = 100;

    Health health;
    Transform root;
    SpriteRenderer bg, fill;
    float top;
    float displayed = 1f;

    static Sprite whiteSprite;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => whiteSprite = null;

    // белый прямоугольник 1x1 юнит, опора слева: заливка меняется масштабом по X
    static Sprite WhiteSprite
    {
        get
        {
            if (whiteSprite == null)
            {
                var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
                tex.SetPixel(0, 0, Color.white);
                tex.Apply();
                whiteSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0f, 0.5f), 1f);
            }
            return whiteSprite;
        }
    }

    void Awake()
    {
        health = GetComponent<Health>();
        if (health == null) { enabled = false; return; }

        top = ComputeTop();                    // до создания спрайтов полоски, иначе они попадут в габариты

        root = new GameObject("HealthBar").transform;
        root.SetParent(transform, false);
        bg = MakeSprite("Bg", 0);
        fill = MakeSprite("Fill", 1);
    }

    SpriteRenderer MakeSprite(string n, int order)
    {
        var go = new GameObject(n);
        go.transform.SetParent(root, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = WhiteSprite;
        sr.sortingOrder = sortingOrder + order;
        return sr;
    }

    void OnDisable()
    {
        if (root != null) root.gameObject.SetActive(false);
    }

    void LateUpdate()
    {
        float target = health.Normalized;

        // вниз плавно, вверх сразу: так же корректно сбрасывается при повторном использовании из пула
        if (smoothSpeed <= 0f || target >= displayed) displayed = target;
        else displayed = Mathf.MoveTowards(displayed, target, smoothSpeed * Time.deltaTime);

        // Max = 0 значит, что Init ещё не вызывали
        bool visible = health.Max > 0f && !health.IsDead && (!hideWhenFull || target < 0.999f);
        if (visible != root.gameObject.activeSelf) root.gameObject.SetActive(visible);
        if (!visible) return;

        // не наследуем масштаб объекта, иначе у крупных врагов полоска раздуется
        Vector3 s = transform.lossyScale;
        root.localScale = new Vector3(Inv(s.x), Inv(s.y), Inv(s.z));

        float y = autoHeight ? top + offsetY : offsetY;
        root.position = transform.position + Vector3.up * y;

        var cam = ViewCamera.Current;
        if (cam != null)
        {
            Vector3 toCam = cam.transform.position - root.position;
            if (toCam.sqrMagnitude > 0.0001f)
                root.rotation = Quaternion.LookRotation(-toCam, cam.transform.up);   // лицом к игроку
        }

        bg.transform.localPosition = new Vector3(-width * 0.5f, 0f, 0f);
        bg.transform.localScale = new Vector3(width, thickness, 1f);
        bg.color = backgroundColor;

        float innerW = Mathf.Max(0f, width - 2f * border);
        float innerH = Mathf.Max(0f, thickness - 2f * border);
        fill.transform.localPosition = new Vector3(-width * 0.5f + border, 0f, -0.001f);
        fill.transform.localScale = new Vector3(innerW * displayed, innerH, 1f);
        fill.color = Color.Lerp(lowColor, fullColor, displayed);
    }

    static float Inv(float v) => Mathf.Abs(v) > 0.0001f ? 1f / v : 1f;

    /// Высота верхней точки модели над позицией объекта (без частиц и следов).
    float ComputeTop()
    {
        bool any = false;
        float result = 0f;
        foreach (var r in GetComponentsInChildren<Renderer>())
        {
            if (r is ParticleSystemRenderer || r is TrailRenderer || r is LineRenderer) continue;
            float y = r.bounds.max.y - transform.position.y;
            if (!any || y > result) { result = y; any = true; }
        }
        return any ? result : 1f;
    }

    // положение и ширина полоски видны в сцене, когда объект выделен
    void OnDrawGizmosSelected()
    {
        float t = Application.isPlaying ? top : ComputeTop();
        float y = autoHeight ? t + offsetY : offsetY;
        var c = Camera.current;
        Quaternion rot = c != null ? c.transform.rotation : Quaternion.identity;

        Gizmos.matrix = Matrix4x4.TRS(transform.position + Vector3.up * y, rot, Vector3.one);
        Gizmos.color = fullColor;
        Gizmos.DrawWireCube(Vector3.zero, new Vector3(width, thickness, 0.001f));
        Gizmos.matrix = Matrix4x4.identity;
    }
}