using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Raycast Settings")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float pickupDistance = 3f;
    [SerializeField] private LayerMask interactMask = ~0;

    [Header("References")]
    [SerializeField] public Inventory inventory = new Inventory();
    [SerializeField] public List<UpgradeData> upgradeDatas;
    [SerializeField] public List<EssenceData> essenceDatas;

    private PlayerInputActions inputActions;
    private LootPickup currentTargetLoot;
    private Tower currentTargetTower;
    private TowerPoint currentTargetPoint;
    //private TestCrafting currentTargetTest;
    public int currentSlot = 0;
    private string interactKey = "E";
    public event Action OnSelectUpgradeChange;

    private UpgradeData SelectedUpgrade =>
        currentSlot >= 0 && currentSlot < upgradeDatas.Count ? upgradeDatas[currentSlot] : null;

    private void Awake()
    {
        inputActions = new PlayerInputActions();

        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        foreach (UpgradeData up in upgradeDatas)
        {
            if (up == null)
            {
                Debug.LogError($"Missing UpgradeData reference in {nameof(upgradeDatas)} on {name}.", this);
                continue;
            }

            inventory.upgradesCounter[up] = 0;
        }

        foreach (EssenceData es in essenceDatas)
        {
            if (es == null)
            {
                Debug.LogError($"Missing EssenceData reference in {nameof(essenceDatas)} on {name}.", this);
                continue;
            }

            inventory.essenceCounter[es] = 5;
        }
    }

    private void OnEnable()
    {
        inputActions.Player.Interact.performed += OnInteract;
        inputActions.Player.SelectSlot.performed += OnSelectSlot;
        InputMode.Changed += OnInputModeChanged;

        OnInputModeChanged(InputMode.IsUI);
    }

    private void OnDisable()
    {
        InputMode.Changed -= OnInputModeChanged;
        inputActions.Player.Interact.performed -= OnInteract;
        inputActions.Player.SelectSlot.performed -= OnSelectSlot;
        inputActions.Player.Disable();
        Hints.ClearPrompt();
    }

    // в меню игровой ввод этого скрипта выключается
    private void OnInputModeChanged(bool ui)
    {
        if (ui) inputActions.Player.Disable();
        else inputActions.Player.Enable();
    }

    private void Update()
    {
        if (InputMode.IsUI)
        {
            Hints.ClearPrompt();
            return;
        }

        FindInSight();
        UpdatePrompt();

        if (currentTargetLoot != null && inputActions.Player.Interact.IsPressed())
        {
            PickupCurrentLoot();
        }
    }

    private void FindInSight()
    {
        currentTargetLoot = null;
        currentTargetTower = null;
        currentTargetPoint = null;
        //currentTargetTest = null;

        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(ray, out RaycastHit hit, pickupDistance, interactMask, QueryTriggerInteraction.Collide))
        {
            currentTargetLoot = hit.collider.GetComponentInParent<LootPickup>();
            if (currentTargetLoot != null) return;

            currentTargetTower = hit.collider.GetComponentInParent<Tower>();
            if (currentTargetTower != null) return;

            currentTargetPoint = hit.collider.GetComponentInParent<TowerPoint>();
            if (currentTargetPoint != null) return;

            //currentTargetTest = hit.collider.GetComponent<TestCrafting>();
        }
    }

    private void UpdatePrompt()
    {
        if (currentTargetLoot != null)
        {
            Hints.SetPrompt(interactKey, $"подобрать {currentTargetLoot.Essence.displayName}");
        }
        else if (currentTargetTower != null)
        {
            var up = SelectedUpgrade;

            if (up == null)
                Hints.SetPrompt(interactKey, "выбери амулет (клавиши слотов)", false);
            else if (!currentTargetTower.CanInstall(out string reason))
                Hints.SetPrompt(interactKey, reason, false);
            else if (inventory.upgradesCounter[up] < 1)
                Hints.SetPrompt(interactKey, $"нет амулета «{up.displayName}»", false);
            else
                Hints.SetPrompt(interactKey, $"установить «{up.displayName}»");
        }
        else if (currentTargetPoint != null)
        {
            Hints.SetPrompt(interactKey, currentTargetPoint.HasTower ? "отозвать защитника" : "выбрать башню");
        }
        // else if (currentTargetTest != null)
        // {
        //     var up = currentTargetTest.upgrade;
        //     Hints.SetPrompt(interactKey, up != null ? $"создать «{up.displayName}»" : "создать");
        // }
        else
        {
            Hints.ClearPrompt();
        }
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        if (InputMode.IsUI) return;

        if (currentTargetLoot != null)
        {
            PickupCurrentLoot();
        }
        if (currentTargetTower != null)
        {
            TryInstallOnTower();
        }
        if (currentTargetPoint != null)
        {
            currentTargetPoint.Interact(inventory, TowerSelectionScreen.Instance);
        }
        // if (currentTargetTest != null)
        // {
        //     Craft(currentTargetTest.upgrade);
        // }
    }

    private void PickupCurrentLoot()
    {
        LootPickup loot = currentTargetLoot;
        if (loot == null) return;

        currentTargetLoot = null;
        inventory.PickupEssence(loot.Essence);
        loot.Collect();
    }

    private void TryInstallOnTower()
    {
        var up = SelectedUpgrade;
        if (up == null) { Hints.Toast("Амулет не выбран"); return; }

        if (!currentTargetTower.CanInstall(out string reason)) { Hints.Toast(reason); return; }

        if (inventory.upgradesCounter[up] < 1) { Hints.Toast($"Нет амулета «{up.displayName}»"); return; }

        if (currentTargetTower.TryInstall(up)) inventory.SpendUpgrade(up);
        else Hints.Toast("Не получилось установить амулет");
    }

    private void OnSelectSlot(InputAction.CallbackContext context)
    {
        int slotNumber = Mathf.RoundToInt(context.ReadValue<float>());

        if (slotNumber >= 1 && slotNumber - 1 < upgradeDatas.Count)
        {
            currentSlot = slotNumber - 1;
        }
        OnSelectUpgradeChange?.Invoke();
    }

    //Надеюсь временно
    private void Craft(UpgradeData data)
    {
        if (GameFlow.Phase != GamePhase.Prep)
        {
            Hints.Toast(Hints.NoCraftInCombat);
            return;
        }

        if (!inventory.TrySpendEssence(data)) Hints.Toast("Не хватает эссенции");
        else inventory.GetUpgrade(data);
    }
}