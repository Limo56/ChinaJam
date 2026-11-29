using System;
using System.Collections;
using UnityEngine;
using System.Collections.Generic;

public enum GamePhase { Prep, Combat, Victory, Defeat }

public class GameFlow : MonoBehaviour
{
    public static GamePhase Phase { get; private set; }
    public static int RoundIndex { get; private set; }
    public static float PrepTimeLeft { get; private set; }
    public static event Action<GamePhase> PhaseChanged;
    private Dictionary<string, WaveSpawner> spawners;
    public static bool HoldPrepTimer { get; set; }

    [SerializeField] LevelData level;
    [SerializeField] ObservationDeck deck;

    bool skipPrep;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { PhaseChanged = null; Phase = GamePhase.Prep; GameFlow.HoldPrepTimer = false; }
    public bool IsTutorial() => level != null && (level.name == "TutorialLevel");

    void Start()
    {
        deck.Health.OnDied += Defeat;
        StartCoroutine(Run());
    }
    void Awake()
    {
        LevelData requestedLevel = SceneFlow.ConsumeSelectedLevel();
        if (requestedLevel != null)
            level = requestedLevel;
        else if (level == null)
            Debug.LogError("Для игровой сцены не назначена LevelData.", this);

        Phase = GamePhase.Prep;
        RoundIndex = 0;
        PrepTimeLeft = 0f;
        spawners = new Dictionary<string, WaveSpawner>();

        foreach (var spawner in FindObjectsByType<WaveSpawner>(
            FindObjectsSortMode.None))
        {
            if (!spawners.TryAdd(spawner.SpawnerID, spawner))
            {
                Debug.LogError(
                    $"Duplicate Spawner ID: {spawner.SpawnerID}"
                );
            }
        }
    }

    /// Кнопка «Начать бой досрочно».
    public void SkipPrep() => skipPrep = true;

    IEnumerator Run()
    {
        for (RoundIndex = 0; RoundIndex < level.rounds.Length; RoundIndex++)
        {
            var round = level.rounds[RoundIndex];

            // Подготовка
            SetPhase(GamePhase.Prep);

            PrepTimeLeft = round.prepTime;
            skipPrep = false;

            while (true)
            {
                if (!HoldPrepTimer)                              // пока идёт обучение, таймер стоит
                {
                    if (skipPrep || PrepTimeLeft <= 0f) break;
                    PrepTimeLeft -= Time.deltaTime;
                }
                yield return null;
            }

            // Бой
            SetPhase(GamePhase.Combat);

            yield return new WaitForSeconds(level.transitionTime);

            // Проходим по волнам раунда
            foreach (var wave in round.waves)
            {
                // Запускаем все спавнеры с данными
                foreach (var spawnerData in wave.spawners)
                {
                    if (spawnerData.wave == null)
                        continue;

                    if (!spawners.TryGetValue(spawnerData.spawnerID, out var spawner))
                    {
                        Debug.LogWarning($"Spawner not found: {spawnerData.spawnerID}");
                        continue;
                    }

                    StartCoroutine(spawner.RunWave(spawnerData.wave));
                }
                yield return new WaitForSeconds(wave.delayAfter);
            }
            yield return new WaitUntil(
                () => EnemyRegistry.Active.Count == 0
            );
            yield return new WaitForSeconds(2);
        }

        Victory();
    }

    void Defeat()
    {
        StopAllCoroutines();
        SetPhase(GamePhase.Defeat);
        Debug.Log("Lose!");
    }
    void Victory()
    {
        StopAllCoroutines();
        SetPhase(GamePhase.Victory);
        Debug.Log("Victory!");
    }
    static void SetPhase(GamePhase p)
    {
        Phase = p;
        PhaseChanged?.Invoke(p);
    }
}