using UnityEngine;

public class TowerPoint : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Tower towerPrefab;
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

    public void Interact(Inventory inventory)
    {
        if (!HasTower)
        {
            BuildTower(towerPrefab); //пока заглушка, потом надо вызывать выбор башни
        }
        else
        {
            RemoveTower(inventory);
        }
    }

    private void BuildTower(Tower tower)
    {
        if (tower == null)
        {
            Debug.LogWarning("Не назначен префаб башни в TowerPoint!", this);
            return;
        }

        currentTower = Instantiate(towerPrefab, buildAnchor.position, buildAnchor.rotation, buildAnchor);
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
