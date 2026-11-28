using System;
using System.Collections;
using UnityEngine;
using System.Collections.Generic;

public enum GamePhase { Prep, Combat, Victory, Defeat }

[CreateAssetMenu(menuName = "TD/Level")]
public class LevelData : ScriptableObject
{
    [Serializable]
    public struct SpawnerData
    {
        public string spawnerID;
        public WaveData wave;
    }

    [Serializable]
    public struct RoundWave
    {
        public SpawnerData[] spawners;
        public float delayAfter;
    }

    [Serializable]
    public struct Round
    {
        public RoundWave[] waves;
        public float prepTime;
    }

    public Round[] rounds;

    public float transitionTime = 1f;
}

public class GameFlow : MonoBehaviour
{
    public static GamePhase Phase { get; private set; }
    public static int RoundIndex { get; private set; }
    public static float PrepTimeLeft { get; private set; }
    public static event Action<GamePhase> PhaseChanged;
    private Dictionary<string, WaveSpawner> spawners;

    [SerializeField] LevelData level;
    [SerializeField] ObservationDeck deck;

    bool skipPrep;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { PhaseChanged = null; Phase = GamePhase.Prep; }

    void Start()
    {
        deck.Health.OnDied += Defeat;
        StartCoroutine(Run());
    }
    void Awake()
    {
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

            while (PrepTimeLeft > 0f && !skipPrep)
            {
                PrepTimeLeft -= Time.deltaTime;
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
            yield return new WaitForSeconds(3);
        }

        //SetPhase(GamePhase.Victory);
        SetPhase(GamePhase.Prep);
        Debug.Log("Victory!");
    }

    void Defeat()
    {
        StopAllCoroutines();
        SetPhase(GamePhase.Defeat);
        Debug.Log("Lose!");
    }
    static void SetPhase(GamePhase p)
    {
        Phase = p;
        PhaseChanged?.Invoke(p);
    }
}