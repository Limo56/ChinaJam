using System;
using UnityEngine;

[Serializable]
public struct GameSettings
{
    public float mouseSensitivity;   // множитель: 1 = как настроено в самом контроллере
    public float masterVolume;       // 0..1
    public float musicVolume;        // 0..1
    public float sfxVolume;          // 0..1

    public static GameSettings Default => new GameSettings
    {
        mouseSensitivity = 1f,
        masterVolume = 1f,
        musicVolume = 0.8f,
        sfxVolume = 0.8f
    };
}

public static class SettingsStore
{
    const string Prefix = "settings.";

    static GameSettings saved, current;
    static bool loaded;

    public static event Action Changed;

    public static GameSettings Current { get { EnsureLoaded(); return current; } }
    public static GameSettings Saved   { get { EnsureLoaded(); return saved; } }
    public static bool IsDirty         { get { EnsureLoaded(); return !Same(current, saved); } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { loaded = false; Changed = null; }

    static void EnsureLoaded()
    {
        if (loaded) return;

        var d = GameSettings.Default;
        saved = new GameSettings
        {
            mouseSensitivity = PlayerPrefs.GetFloat(Prefix + "mouse", d.mouseSensitivity),
            masterVolume     = PlayerPrefs.GetFloat(Prefix + "master", d.masterVolume),
            musicVolume      = PlayerPrefs.GetFloat(Prefix + "music", d.musicVolume),
            sfxVolume        = PlayerPrefs.GetFloat(Prefix + "sfx", d.sfxVolume)
        };
        current = saved;
        loaded = true;
    }

    /// Применить сразу, без записи на диск (слайдеры).
    public static void Preview(GameSettings s)
    {
        EnsureLoaded();
        current = s;
        Changed?.Invoke();
    }

    /// Кнопка «Сохранить».
    public static void Save()
    {
        EnsureLoaded();
        saved = current;

        PlayerPrefs.SetFloat(Prefix + "mouse", saved.mouseSensitivity);
        PlayerPrefs.SetFloat(Prefix + "master", saved.masterVolume);
        PlayerPrefs.SetFloat(Prefix + "music", saved.musicVolume);
        PlayerPrefs.SetFloat(Prefix + "sfx", saved.sfxVolume);
        PlayerPrefs.Save();
    }

    /// Откат несохранённых изменений.
    public static void Revert()
    {
        EnsureLoaded();
        if (Same(current, saved)) return;
        current = saved;
        Changed?.Invoke();
    }

    static bool Same(GameSettings a, GameSettings b) =>
        Mathf.Approximately(a.mouseSensitivity, b.mouseSensitivity) &&
        Mathf.Approximately(a.masterVolume, b.masterVolume) &&
        Mathf.Approximately(a.musicVolume, b.musicVolume) &&
        Mathf.Approximately(a.sfxVolume, b.sfxVolume);
}