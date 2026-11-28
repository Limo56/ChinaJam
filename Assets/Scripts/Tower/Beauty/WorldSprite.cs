using UnityEngine;

[DefaultExecutionOrder(1000)]                 // после движения камеры, чтобы не отставать на кадр
[RequireComponent(typeof(SpriteRenderer))]
public class WorldSprite : MonoBehaviour
{
    [Header("Вид")]
    public float height = 1f;                 // высота в юнитах сцены, ширина по пропорциям спрайта
    public Color tint = Color.white;
    public int sortingOrder = 50;
    public bool yawOnly = false;              // true: только вокруг вертикали, спрайт всегда стоит прямо

    SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.sortingOrder = sortingOrder;
    }

    public WorldSprite(Sprite sprite, Vector3 position)
    {
        Show(sprite, position);
    }

    /// Показать спрайт в точке (мировые координаты).
    public void Show(Sprite sprite, Vector3 position)
    {
        if (sr == null) sr = GetComponent<SpriteRenderer>();

        sr.sprite = sprite;
        sr.color = tint;
        sr.sortingOrder = sortingOrder;
        transform.position = position;
        ApplySize();
        gameObject.SetActive(true);
        Face();                               // сразу повернуть, без кадра с неверным углом
    }

    public void SetPosition(Vector3 position) => transform.position = position;

    public void Hide() => gameObject.SetActive(false);
    public void Kill() => Destroy(gameObject);

    /// Если поменял height в рантайме.
    public void ApplySize()
    {
        if (sr == null || sr.sprite == null) return;
        float h = sr.sprite.bounds.size.y;
        transform.localScale = Vector3.one * (h > 0.0001f ? height / h : 1f);
    }

    void LateUpdate() => Face();

    void Face()
    {
        var cam = ViewCamera.Current;
        if (cam == null) return;

        Vector3 toCam = cam.transform.position - transform.position;
        if (yawOnly) toCam.y = 0f;
        if (toCam.sqrMagnitude < 0.0001f) return;

        // «лицом» к камере; верх либо по камере (свободный взгляд), либо по миру (yawOnly)
        transform.rotation = Quaternion.LookRotation(-toCam, yawOnly ? Vector3.up : cam.transform.up);
    }

    /// Разовый спрайт: создаётся, показывается и сам удаляется через lifetime секунд (0 = не удалять).
    public static WorldSprite Spawn(Sprite sprite, Vector3 position, float height = 1f, float lifetime = 0f)
    {
        var go = new GameObject("WorldSprite");
        go.SetActive(false);                  // чтобы Awake сработал уже после настройки
        var ws = go.AddComponent<WorldSprite>();
        ws.height = height;
        go.SetActive(true);
        ws.Show(sprite, position);

        if (lifetime > 0f) Destroy(go, lifetime);
        return ws;
    }

    [ContextMenu("Diagnose")]
    public void Diagnose()
    {
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        var cam = ViewCamera.Current;
        var sb = new System.Text.StringBuilder();

        sb.AppendLine($"[{name}] sprite={(sr.sprite ? sr.sprite.name : "NULL")}, enabled={sr.enabled}, activeInHierarchy={gameObject.activeInHierarchy}");
        sb.AppendLine($"цвет={sr.color} (alpha {sr.color.a})");
        sb.AppendLine($"мировая позиция={transform.position}, lossyScale={transform.lossyScale}, мировой размер={sr.bounds.size}");
        sb.AppendLine($"слой={LayerMask.LayerToName(gameObject.layer)}");

        if (cam == null) sb.AppendLine("КАМЕРА НЕ НАЙДЕНА");
        else
        {
            float dist = Vector3.Distance(cam.transform.position, transform.position);
            bool inMask = (cam.cullingMask & (1 << gameObject.layer)) != 0;
            sb.AppendLine($"камера={cam.name}, дистанция={dist:0.##}, nearClip={cam.nearClipPlane}, слой виден камере={inMask}");
        }

        sb.AppendLine($"isVisible={sr.isVisible} (true = попадает в кадр какой-либо камеры, включая Scene View)");
        Debug.Log(sb.ToString(), this);
    }
}