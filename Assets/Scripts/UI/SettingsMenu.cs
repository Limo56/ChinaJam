using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [Header("Слайдеры")]
    [SerializeField] Slider sensitivity;
    [SerializeField] Slider master;
    [SerializeField] Slider music;
    [SerializeField] Slider sfx;

    [Header("Подписи значений (необязательно)")]
    [SerializeField] TMP_Text sensitivityLabel;
    [SerializeField] TMP_Text masterLabel;
    [SerializeField] TMP_Text musicLabel;
    [SerializeField] TMP_Text sfxLabel;

    [Header("Пробное воспроизведение")]
    [SerializeField] AudioSource sfxPreview;        // выход: группа SFX, Play On Awake выключен, клип короткий
    [SerializeField] AudioSource musicPreview;      // выход: группа Music; пусто, если музыка и так играет
    [SerializeField] float previewInterval = 0.15f;

    float lastPreview;

    void Awake()
    {
        sensitivity.minValue = 0.1f; sensitivity.maxValue = 3f;
        foreach (var s in new[] { master, music, sfx }) { s.minValue = 0f; s.maxValue = 1f; }

        sensitivity.onValueChanged.AddListener(OnSensitivity);
        master.onValueChanged.AddListener(OnMaster);
        music.onValueChanged.AddListener(OnMusic);
        sfx.onValueChanged.AddListener(OnSfx);

        // окно открывается в паузе: пробные звуки не должны глушиться AudioListener.pause
        if (sfxPreview != null) sfxPreview.ignoreListenerPause = true;
        if (musicPreview != null) musicPreview.ignoreListenerPause = true;
    }

    void OnEnable() => RefreshFromCurrent();

    // окно закрылось любым способом (Назад, Esc, Resume): несохранённое откатываем
    void OnDisable()
    {
        SettingsStore.Revert();
        if (musicPreview != null) musicPreview.Stop();
    }

    void RefreshFromCurrent()
    {
        var s = SettingsStore.Current;
        sensitivity.SetValueWithoutNotify(s.mouseSensitivity);     // без событий: никаких пробных звуков при открытии
        master.SetValueWithoutNotify(s.masterVolume);
        music.SetValueWithoutNotify(s.musicVolume);
        sfx.SetValueWithoutNotify(s.sfxVolume);
        UpdateLabels(s);
    }

    void OnSensitivity(float v) { var s = SettingsStore.Current; s.mouseSensitivity = v; Apply(s); }
    void OnMaster(float v)      { var s = SettingsStore.Current; s.masterVolume = v;     Apply(s); PlaySfxPreview(); }
    void OnMusic(float v)       { var s = SettingsStore.Current; s.musicVolume = v;      Apply(s); PlayMusicPreview(); }
    void OnSfx(float v)         { var s = SettingsStore.Current; s.sfxVolume = v;        Apply(s); PlaySfxPreview(); }

    void Apply(GameSettings s)
    {
        SettingsStore.Preview(s);        // действует сразу, на диск не пишется
        UpdateLabels(s);
    }

    void UpdateLabels(GameSettings s)
    {
        if (sensitivityLabel != null) sensitivityLabel.text = $"{s.mouseSensitivity:0.0}x";
        if (masterLabel != null) masterLabel.text = $"{Mathf.RoundToInt(s.masterVolume * 100)}%";
        if (musicLabel != null) musicLabel.text = $"{Mathf.RoundToInt(s.musicVolume * 100)}%";
        if (sfxLabel != null) sfxLabel.text = $"{Mathf.RoundToInt(s.sfxVolume * 100)}%";
    }

    // --- пробные звуки ---

    void PlaySfxPreview()
    {
        if (sfxPreview == null || Time.unscaledTime - lastPreview < previewInterval) return;
        lastPreview = Time.unscaledTime;
        sfxPreview.Play();
    }

    void PlayMusicPreview()
    {
        if (musicPreview != null && !musicPreview.isPlaying) musicPreview.Play();
    }

    // --- кнопки ---

    /// «Сохранить»
    public void Save()
    {
        SettingsStore.Save();
        Hints.Toast("Настройки сохранены");
    }

    /// «По умолчанию»: значения встают в слайдеры, но на диск попадут только после «Сохранить»
    public void ResetToDefaults()
    {
        SettingsStore.Preview(GameSettings.Default);
        RefreshFromCurrent();
    }
}