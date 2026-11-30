using System;
using System.Collections.Generic;
using UnityEngine;

public enum StepGoal { Move, PickupEssence, CraftAmulet, PlaceTower, InstallAmulet }

[Serializable]
public class TutorialStep
{
    [TextArea] public string message;
    public StepGoal goal;
    public float amount = 1f;           // метры для Move, иначе число действий
    public Transform markerTarget;      // необязательно
}

public class TutorialController : MonoBehaviour
{
    public static TutorialController Instance { get; private set; }

    const string DoneKey = "tutorial.completed";

    [SerializeField] TutorialStep[] steps;
    [SerializeField] Transform player;

    [Header("Стартовый лут")]
    [SerializeField] UpgradeData tutorialAmulet;     // его стоимость определяет, сколько эссенции выложить
    [SerializeField] TowerData[] tutorialTowers;
    [SerializeField] Transform lootSpawn;

    [Header("Маркер и звук")]
    [SerializeField] WorldSprite marker;
    [SerializeField] Sprite markerSprite;
    [SerializeField] float markerHeight = 1.5f;
    [SerializeField] SoundData stepDoneSound;

    readonly Dictionary<StepGoal, float> progress = new();
    int index;
    Vector3 lastPos;
    FirstPersonController movementController;
    float lastMovementDistance;
    bool startLootSpawned;
    bool running;

    void Awake()
    {
        Instance = this;
        running = SceneFlow.IsTutorialRun && steps != null && steps.Length > 0;
        GameFlow.HoldPrepTimer = running;            // ставим в Awake, до старта цикла подготовки

        if (SceneFlow.IsTutorialRun && !running)
            Debug.LogError("Для обучающего уровня не заданы шаги TutorialController.", this);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        Unsubscribe();
    }

    void Start()
    {
        if (!running) return;

        if (player == null)
        {
            PlayerInteraction playerInteraction = FindFirstObjectByType<PlayerInteraction>();
            if (playerInteraction != null) player = playerInteraction.transform;
        }
        if (player == null)
        {
            Debug.LogError("Для обучения не найден игрок.", this);
            running = false;
            GameFlow.HoldPrepTimer = false;
            return;
        }

        movementController = player.GetComponent<FirstPersonController>();
        if (movementController != null)
            lastMovementDistance = movementController.TotalHorizontalDistanceMoved;

        foreach (StepGoal g in Enum.GetValues(typeof(StepGoal))) progress[g] = 0f;

        TutorialStep pickupStep = Array.Find(steps, step => step.goal == StepGoal.PickupEssence);
        if (pickupStep == null)
        {
            Debug.LogError("В обучении не задан шаг подбора эссенции.", this);
            running = false;
            GameFlow.HoldPrepTimer = false;
            return;
        }

        lastPos = player.position;

        GameEvents.EssencePicked  += OnEssence;
        GameEvents.AmuletCrafted  += OnCraft;
        GameEvents.TowerPlaced    += OnTower;
        GameEvents.AmuletInstalled += OnInstall;

        ShowStep();
    }

    void Update()
    {
        if (!running) return;

        // метры по земле, без прыжков
        if (movementController != null)
        {
            float currentDistance = movementController.TotalHorizontalDistanceMoved;
            progress[StepGoal.Move] += currentDistance - lastMovementDistance;
            lastMovementDistance = currentDistance;
        }
        else
        {
            Vector3 d = player.position - lastPos;
            d.y = 0f;
            progress[StepGoal.Move] += d.magnitude;
        }

        lastPos = player.position;

        Evaluate();
    }

    void OnEssence() => Add(StepGoal.PickupEssence);
    void OnCraft()   => Add(StepGoal.CraftAmulet);
    void OnTower()   => Add(StepGoal.PlaceTower);
    void OnInstall() => Add(StepGoal.InstallAmulet);

    void Add(StepGoal goal) { if (running) { progress[goal] += 1f; Evaluate(); } }

    // шаги выполняются по состоянию: действие, сделанное заранее, засчитывается
    void Evaluate()
    {
        while (running && progress[steps[index].goal] >= steps[index].amount)
        {
            AudioManager.PlayUI(stepDoneSound);
            index++;
            if (index >= steps.Length) { Complete(); return; }
            ShowStep();
        }
    }

    void ShowStep()
    {
        var step = steps[index];

        if (step.goal == StepGoal.PickupEssence && !startLootSpawned)
        {
            if (!SpawnStartLoot(out int pickupCount))
            {
                running = false;
                GameFlow.HoldPrepTimer = false;
                Unsubscribe();
                Hints.ClearObjective();
                if (marker != null) marker.Hide();
                return;
            }

            step.amount = pickupCount;
            startLootSpawned = true;
        }

        Hints.SetObjective($"Обучение {index + 1}/{steps.Length}\n{step.message}");

        if (marker != null)
        {
            if (step.markerTarget != null && markerSprite != null)
                marker.Show(markerSprite, step.markerTarget.position + Vector3.up * markerHeight);
            else marker.Hide();
        }
    }

    void Complete()
    {
        running = false;
        PlayerPrefs.SetInt(DoneKey, 1);
        PlayerPrefs.Save();

        Unsubscribe();
        Hints.ClearObjective();
        if (marker != null) marker.Hide();

        GameFlow.HoldPrepTimer = false;              // таймер подготовки пошёл с полного значения
        Hints.Toast("Готово! Время подготовки пошло: успей усилить оборону");
    }

    /// Кнопка «Пропустить обучение» в меню паузы.
    public void Skip()
    {
        if (running) Complete();
    }

    /// Кнопка «Пройти обучение заново» в настройках (действует со следующей игры).
    public static void ResetProgress()
    {
        PlayerPrefs.DeleteKey(DoneKey);
        PlayerPrefs.DeleteKey("hint.firstCombat");
        PlayerPrefs.DeleteKey("hint.firstPrepAfterCombat");
        PlayerPrefs.Save();
    }

    bool SpawnStartLoot(out int spawnedCount)
    {
        spawnedCount = 0;
        if (tutorialAmulet == null)
        {
            Debug.LogError("Для обучения не назначен амулет для стартового лута.", this);
            return false;
        }

        if (tutorialAmulet.cost == null)
        {
            Debug.LogError("У амулета для обучения не задана стоимость.", tutorialAmulet);
            return false;
        }

        if (tutorialTowers == null || tutorialTowers.Length != 3)
        {
            Debug.LogError("Для обучения нужно назначить три башни.", this);
            return false;
        }

        var requiredEssence = new Dictionary<EssenceData, int>();
        foreach (var cost in tutorialAmulet.cost)
        {
            if (!AddRequiredEssence(requiredEssence, cost.essence, cost.amount))
                return false;
        }

        foreach (TowerData tower in tutorialTowers)
        {
            if (tower == null)
            {
                Debug.LogError("В ChooseOption не назначена башня для обучения.", this);
                return false;
            }

            if (tower.buildCost == null)
            {
                Debug.LogError($"У башни '{tower.name}' не задана стоимость.", tower);
                return false;
            }

            foreach (var cost in tower.buildCost)
            {
                if (!AddRequiredEssence(requiredEssence, cost.essence, cost.amount))
                    return false;
            }
        }

        Vector3 spawnPosition = lootSpawn != null
            ? lootSpawn.position
            : player.position + player.forward * 2f;

        foreach (var cost in requiredEssence)
        {
            for (int i = 0; i < cost.Value; i++)
            {
                Vector3 offset = new Vector3(spawnedCount % 4, 0f, spawnedCount / 4) * 0.4f;
                LootPool.Spawn(cost.Key, spawnPosition + offset);
                spawnedCount++;
            }
        }

        if (spawnedCount == 0)
        {
            Debug.LogError("В обучении не задана стоимость для стартовой эссенции.", this);
            return false;
        }

        return true;
    }

    bool AddRequiredEssence(Dictionary<EssenceData, int> requiredEssence, EssenceData essence, int amount)
    {
        if (amount < 0 || (amount > 0 && essence == null))
        {
            Debug.LogError("В стоимости обучения указана некорректная эссенция.", this);
            return false;
        }

        if (amount == 0) return true;

        requiredEssence.TryGetValue(essence, out int currentAmount);
        requiredEssence[essence] = currentAmount + amount;
        return true;
    }

    void Unsubscribe()
    {
        GameEvents.EssencePicked  -= OnEssence;
        GameEvents.AmuletCrafted  -= OnCraft;
        GameEvents.TowerPlaced    -= OnTower;
        GameEvents.AmuletInstalled -= OnInstall;
    }
}