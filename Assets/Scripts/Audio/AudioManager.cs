using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public enum MusicTrack { None, MainMenu, Prep, Combat, Crafting }

[Serializable]
public class MusicEntry
{
    public MusicTrack track;
    public AudioClip clip;
    [Range(0f, 1f)] public float volume = 1f;
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Микшер (группы из MainMixer)")]
    [SerializeField] AudioMixerGroup musicGroup;
    [SerializeField] AudioMixerGroup sfxGroup;

    [Header("Музыка")]
    [SerializeField] MusicEntry[] music;
    [SerializeField] float fadeTime = 1.5f;
    [SerializeField] bool followGamePhases = true;     // Prep → музыка подготовки, Combat → музыка боя
    [SerializeField] bool musicPlaysInPause = true;
    [SerializeField, Range(0f, 1f)] float backgroundMusicVolumeWhileCrafting = 0.2f;

    [Header("Эффекты")]
    [SerializeField] int voiceCount = 24;
    [SerializeField] SoundData defaultButtonClick;

    class Voice
    {
        public AudioSource src;
        public SoundData sound;
        public float startTime;
    }

    readonly AudioSource[] musicSources = new AudioSource[2];
    readonly float[] musicTargets = new float[2];
    AudioSource craftingMusicSource;
    float craftingMusicTarget;
    bool craftingMode;
    int activeMusic;
    MusicTrack currentTrack = MusicTrack.None;

    Voice[] voices;
    readonly Dictionary<SoundData, float> lastPlayed = new();
    Transform listener;

    // ---------- статический доступ (безопасен, даже если менеджера нет в сцене) ----------

    public static SoundData DefaultClick => Instance != null ? Instance.defaultButtonClick : null;

    public static void SetMusic(MusicTrack track) { if (Instance != null) Instance.PlayMusic(track); }
    public static void SetCraftingMode(bool enabled) { if (Instance != null) Instance.PlayCraftingMusic(enabled); }
    public static void PlaySfx(SoundData sound, Vector3 position) { if (Instance != null) Instance.Play(sound, position, false); }
    public static void PlayUI(SoundData sound) { if (Instance != null) Instance.Play(sound, Vector3.zero, true); }

    // ---------- жизненный цикл ----------

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }   // второй менеджер в другой сцене самоуничтожается
        Instance = this;
        Debug.Log($"AudioManager: {gameObject.name} is now the singleton instance.");
        DontDestroyOnLoad(gameObject);                           // объект должен лежать в корне сцены

        BuildMusicSources();
        BuildVoices();
    }

    void OnEnable()  => GameFlow.PhaseChanged += OnPhase;
    void OnDisable() => GameFlow.PhaseChanged -= OnPhase;

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void OnPhase(GamePhase phase)
    {
        if (!followGamePhases) return;

        switch (phase)
        {
            case GamePhase.Prep:   SetMusic(MusicTrack.Prep);   break;
            case GamePhase.Combat: SetMusic(MusicTrack.Combat); break;
            default:               SetMusic(MusicTrack.None);   break;   // победа/поражение: музыка затихает
        }
    }

    // ---------- музыка ----------

    void BuildMusicSources()
    {
        for (int i = 0; i < 2; i++)
        {
            musicSources[i] = CreateMusicSource("Music" + i);
        }

        craftingMusicSource = CreateMusicSource("CraftingMusic");
    }

    AudioSource CreateMusicSource(string sourceName)
    {
        var go = new GameObject(sourceName);
        go.transform.SetParent(transform, false);

        var source = go.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;
        source.spatialBlend = 0f;
        source.outputAudioMixerGroup = musicGroup;
        source.ignoreListenerPause = musicPlaysInPause;
        return source;
    }

    public void PlayMusic(MusicTrack track)
    {
        if (track == currentTrack) return;
        currentTrack = track;

        musicTargets[activeMusic] = 0f;                        // прежний трек затухает

        var entry = FindEntry(track);
        if (entry == null || entry.clip == null) return;       // None: просто тишина

        activeMusic = 1 - activeMusic;                         // новый трек идёт на второй канал
        var s = musicSources[activeMusic];
        s.clip = entry.clip;
        s.volume = 0f;
        s.Play();
        musicTargets[activeMusic] = entry.volume;
    }

    MusicEntry FindEntry(MusicTrack track)
    {
        if (music == null) return null;
        foreach (var e in music)
            if (e != null && e.track == track) return e;
        return null;
    }

    void PlayCraftingMusic(bool enabled)
    {
        if (craftingMode == enabled) return;

        if (enabled)
        {
            var entry = FindEntry(MusicTrack.Crafting);
            if (entry == null || entry.clip == null)
            {
                Debug.LogWarning("Не назначен трек крафта в AudioManager.", this);
                return;
            }

            if (craftingMusicSource.clip != entry.clip || !craftingMusicSource.isPlaying)
            {
                craftingMusicSource.clip = entry.clip;
                craftingMusicSource.volume = 0f;
                craftingMusicSource.Play();
            }

            craftingMusicTarget = entry.volume;
        }
        else
        {
            craftingMusicTarget = 0f;
        }

        craftingMode = enabled;
    }

    void Update()
    {
        // громкость движется к цели каждый кадр: смена трека посреди перехода ничего не ломает
        float step = Time.unscaledDeltaTime / Mathf.Max(0.01f, fadeTime);   // работает и в паузе (timeScale = 0)
        float backgroundTargetMultiplier = craftingMode ? backgroundMusicVolumeWhileCrafting : 1f;
        for (int i = 0; i < 2; i++)
        {
            var s = musicSources[i];
            if (!s.isPlaying) continue;

            s.volume = Mathf.MoveTowards(s.volume, musicTargets[i] * backgroundTargetMultiplier, step);
            if (musicTargets[i] <= 0f && s.volume <= 0.001f) s.Stop();
        }

        if (craftingMusicSource.isPlaying)
        {
            craftingMusicSource.volume = Mathf.MoveTowards(craftingMusicSource.volume, craftingMusicTarget, step);
            if (!craftingMode && craftingMusicSource.volume <= 0.001f) craftingMusicSource.Stop();
        }
    }

    // ---------- эффекты ----------

    void BuildVoices()
    {
        voices = new Voice[voiceCount];
        for (int i = 0; i < voiceCount; i++)
        {
            var go = new GameObject("Voice" + i);
            go.transform.SetParent(transform, false);

            var s = go.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.outputAudioMixerGroup = sfxGroup;
            s.rolloffMode = AudioRolloffMode.Linear;
            voices[i] = new Voice { src = s };
        }
    }

    void Play(SoundData sound, Vector3 position, bool ui)
    {
        if (sound == null || sound.clips == null || sound.clips.Length == 0) return;

        float now = Time.unscaledTime;

        // слишком часто
        if (lastPlayed.TryGetValue(sound, out float last) && now - last < sound.cooldown) return;

        // слишком далеко от игрока: не тратим на него голос
        bool spatial = !ui && sound.spatialBlend > 0f;
        if (spatial && IsTooFar(position, sound.maxDistance)) return;

        // слишком много копий этого звука сразу
        int same = 0;
        foreach (var v in voices)
            if (v.sound == sound && v.src.isPlaying) same++;
        if (same >= sound.maxVoices) return;

        var voice = GetVoice();
        var src = voice.src;

        src.clip = sound.clips[UnityEngine.Random.Range(0, sound.clips.Length)];
        src.volume = sound.volume;
        src.pitch = UnityEngine.Random.Range(sound.pitchRange.x, sound.pitchRange.y);
        src.spatialBlend = ui ? 0f : sound.spatialBlend;
        src.minDistance = sound.minDistance;
        src.maxDistance = sound.maxDistance;
        src.ignoreListenerPause = ui;                           // звуки интерфейса слышны и при паузе
        src.transform.position = position;
        src.Play();

        voice.sound = sound;
        voice.startTime = now;
        lastPlayed[sound] = now;
    }

    // свободный голос, а если все заняты, самый давний: новый звук важнее
    Voice GetVoice()
    {
        Voice oldest = voices[0];
        foreach (var v in voices)
        {
            if (!v.src.isPlaying) return v;
            if (v.startTime < oldest.startTime) oldest = v;
        }
        return oldest;
    }

    bool IsTooFar(Vector3 pos, float maxDistance)
    {
        if (listener == null)
        {
            var l = FindFirstObjectByType<AudioListener>();
            if (l == null) return false;
            listener = l.transform;
        }
        return (pos - listener.position).sqrMagnitude > maxDistance * maxDistance;
    }
}