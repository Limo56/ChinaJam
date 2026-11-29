using UnityEngine;
using UnityEngine.Audio;

public class AudioSettingsApplier : MonoBehaviour
{
    [SerializeField] AudioMixer mixer;
    [SerializeField] string masterParam = "MasterVolume";
    [SerializeField] string musicParam = "MusicVolume";
    [SerializeField] string sfxParam = "SFXVolume";

    void OnEnable() => SettingsStore.Changed += Apply;
    void OnDisable() => SettingsStore.Changed -= Apply;

    // в Awake микшер ещё может перезаписать параметры снимком, поэтому применяем в Start
    void Start() => Apply();

    void Apply()
    {
        var s = SettingsStore.Current;
        mixer.SetFloat(masterParam, ToDb(s.masterVolume));
        mixer.SetFloat(musicParam, ToDb(s.musicVolume));
        mixer.SetFloat(sfxParam, ToDb(s.sfxVolume));
    }

    // слайдер линейный, а громкость воспринимается логарифмически
    static float ToDb(float v) => v <= 0.0001f ? -80f : Mathf.Log10(v) * 20f;
}