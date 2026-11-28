using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Raycast Settings")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float pickupDistance = 3f;
    [SerializeField] private LayerMask interactMask = ~0;

    [Header("References")]
    [SerializeField] private Inventory inventory = new Inventory();
    [SerializeField] public List<UpgradeData> upgradeDatas;
    [SerializeField] public List<EssenceData> essenceDatas;

    private PlayerInputActions inputActions;
    private LootPickup currentTargetLoot;
    private Tower currentTargetTower;
    private TowerPoint currentTargetPoint;
    private TestCrafting currentTargetTest;
    private int currentSlot = 1;

    private void Awake()
    {
        inputActions = new PlayerInputActions();

        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        foreach(UpgradeData up in upgradeDatas)
        {
            inventory.upgradesCounter[up] = 0;
        }

        foreach(EssenceData es in essenceDatas)
        {
            inventory.essenceCounter[es] = 0;
        }
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
        inputActions.Player.Interact.performed += OnInteract;
        inputActions.Player.SelectSlot.performed += OnSelectSlot;
    }

    private void OnDisable()
    {
        inputActions.Player.Interact.performed -= OnInteract;
        inputActions.Player.SelectSlot.performed -= OnSelectSlot;
        inputActions.Player.Disable();
    }

    private void Update()
    {
        FindInSight();
    }

    private void FindInSight()
    {
        currentTargetLoot = null;
        currentTargetTower = null;
        currentTargetPoint = null;
        currentTargetTest = null;

        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(ray, out RaycastHit hit, pickupDistance, interactMask, QueryTriggerInteraction.Collide))
        {
            currentTargetLoot = hit.collider.GetComponentInParent<LootPickup>();
            if (currentTargetLoot != null) return;

            currentTargetTower = hit.collider.GetComponentInParent<Tower>();
            if (currentTargetTower != null) return;
            
            currentTargetPoint = hit.collider.GetComponentInParent<TowerPoint>();
            if (currentTargetPoint != null) return;

            currentTargetTest = hit.collider.GetComponent<TestCrafting>();
        }
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        if (!(currentTargetLoot == null))
        {
            Debug.Log("Loot!");
            inventory.PickupEssence(currentTargetLoot.Essence);
            currentTargetLoot.Collect();

            currentTargetLoot = null;
        }
        if (!(currentTargetTower == null))
        {
            Debug.Log("Tower!");
            if (inventory.upgradesCounter[upgradeDatas[currentSlot]] < 1)
            {
                Debug.Log("Недостаточно апгрейдов!");
                return;
            }
            if (!currentTargetTower.TryInstall(upgradeDatas[currentSlot]))
            {
                Debug.Log("Не получилось");
            }
            else
            {
                inventory.SpendUpgrade(upgradeDatas[currentSlot]);
            }
        }
        if (!(currentTargetPoint == null))
        {
            Debug.Log("TowerPoint!");
            currentTargetPoint.Interact(inventory);
        }
        if (!(currentTargetTest == null))
        {
            Debug.Log("CraftingTest!");
            UpgradeData data = currentTargetTest.upgrade;
            Craft(data);
        }
    }

    private void OnSelectSlot(InputAction.CallbackContext context)
    {
        // Получаем номер нажатой клавиши (от 1 до 10)
        int slotNumber = Mathf.RoundToInt(context.ReadValue<float>());

        Debug.Log($"Выбран слот №{slotNumber} (индекс: {slotNumber})");
        if(slotNumber - 1 < upgradeDatas.Count)
        {
            currentSlot = slotNumber - 1;
            //inventory.GetUpgrade(upgradeDatas[slotNumber - 1]);
        }
        //SelectItem(slotIndex);
    }

    //Надеюсь временно
    private void Craft(UpgradeData data)
    {
        if (!inventory.TrySpendEssence(data))
        {
            Debug.Log("Не удалось скрафтить!");
        }
        else
        {
            inventory.GetUpgrade(data);
        }
    }
}
