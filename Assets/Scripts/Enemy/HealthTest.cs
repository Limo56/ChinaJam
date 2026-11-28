using UnityEngine;

[RequireComponent(typeof(Health))]
public class HealthTest : MonoBehaviour
{
    [Header("Тест")]
    public float maxHp = 100f;
    public float damagePerTick = 10f;
    public float tickInterval = 0.5f;
    public bool autoRespawn = true;        // после смерти ждать и начать заново (проверка сброса)
    public float respawnDelay = 2f;

    Health health;
    float timer;
    float respawnTimer;

    void Awake()
    {
        health = GetComponent<Health>();
        health.OnDamaged += d => Debug.Log($"[{name}] -{d:0.#} хп, осталось {health.Current:0.#}/{health.Max:0.#}");
        health.OnDied += () => Debug.Log($"[{name}] умер", this);
    }

    void Start() => ResetHealth();

    void ResetHealth()
    {
        health.Init(maxHp);
        timer = 0f;
        respawnTimer = 0f;
    }

    void Update()
    {
        if (health.IsDead)
        {
            if (!autoRespawn) return;
            respawnTimer += Time.deltaTime;
            if (respawnTimer >= respawnDelay) ResetHealth();
            return;
        }

        timer += Time.deltaTime;
        if (timer >= tickInterval)
        {
            timer -= tickInterval;
            health.TakeDamage(new DamageInfo { amount = damagePerTick });
        }
    }

    // простая полоска хп над объектом, без UI-префабов
    void OnGUI()
    {
        var cam = Camera.main;
        if (cam == null) return;

        Vector3 sp = cam.WorldToScreenPoint(transform.position + Vector3.up * 1.2f);
        if (sp.z < 0f) return;

        float w = 60f, h = 8f;
        var bg = new Rect(sp.x - w / 2f, Screen.height - sp.y, w, h);
        GUI.color = Color.black;
        GUI.DrawTexture(bg, Texture2D.whiteTexture);
        GUI.color = health.IsDead ? Color.gray : Color.green;
        GUI.DrawTexture(new Rect(bg.x, bg.y, w * health.Normalized, h), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }
}