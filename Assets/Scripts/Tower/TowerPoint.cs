using UnityEngine;

public class TowerPoint : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Transform buildAnchor; // Точка спавна

    private Tower currentTower;

    public bool HasTower => currentTower != null;

    private void Awake()
    {
        if (buildAnchor == null)
        {
            buildAnchor = transform;
        }
    }

    public void Interact(Inventory inventory, TowerSelectionScreen selectionScreen)
    {
        if (!HasTower)
        {
            if (selectionScreen == null)
            {
                Debug.LogError("Не найден экран выбора башни.", this);
                return;
            }

            selectionScreen.OpenFor(this, inventory);
        }
        else
        {
            RemoveTower(inventory);
        }
    }

    public bool TryBuildTower(TowerData data, Inventory inventory)
    {
        if (HasTower)
        {
            Debug.LogWarning("На постаменте уже установлена башня.", this);
            return false;
        }

        if (data == null || inventory == null)
        {
            Debug.LogError("Для постройки башни нужны TowerData и Inventory.", this);
            return false;
        }

        if (data.towerPrefab == null)
        {
            Debug.LogError($"Для башни '{data.name}' не назначен префаб.", data);
            return false;
        }

        if (!inventory.CanAfford(data)) return false;

        var tower = Instantiate(data.towerPrefab, buildAnchor.position, buildAnchor.rotation, buildAnchor);
        if (tower == null)
        {
            Debug.LogError("Не удалось создать префаб башни.", this);
            return false;
        }

        tower.data = data;
        if (!inventory.TrySpendEssence(data))
        {
            Destroy(tower.gameObject);
            return false;
        }

        currentTower = tower;
        GameEvents.RaiseTowerPlaced();
        return true;
    }

    private void RemoveTower(Inventory inventory)
    {
        if (currentTower == null) return;

        if (inventory != null)
        {
            inventory.ReturnUpgrades(currentTower.installed);
        }

        Destroy(currentTower.gameObject);
        currentTower = null;
    }
}
