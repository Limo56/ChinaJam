using UnityEngine;

public abstract class ProjectileVisual : MonoBehaviour
{
    [Tooltip("Необязательно: свой материал (например, аддитивный Particles/Unlit). Пусто = стандартный спрайтовый.")]
    public Material material;

    /// Сколько секунд снаряд остаётся в сцене после прилёта (пока дотухает след).
    public virtual float LingerTime => 0f;

    public abstract void OnLaunch(Color tint, float scale);
    public virtual void Tick(float travelled, float remaining, Vector3 dir) { }
    public virtual void OnArrive() { }

    protected Material Mat => material != null ? material : ProceduralSprites.DefaultMaterial;

    /// flat = лежит в плоскости XZ (для вида сверху), иначе смотрит вдоль +Z.
    protected SpriteRenderer MakeSprite(Transform parent, string name, Sprite sprite, bool flat)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        if (flat) go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sharedMaterial = Mat;
        return sr;
    }
}