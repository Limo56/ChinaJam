using UnityEngine;
using System.Collections;
using System;
using System.Collections.Generic;

public class Inventory
{
    [SerializeField] public Dictionary<EssenceData, int> essenceCounter = new Dictionary<EssenceData, int>();
    [SerializeField] public Dictionary<UpgradeData, int> upgradesCounter = new Dictionary<UpgradeData, int>();
    public event Action OnInventoryChanged;
    public void PickupEssence(EssenceData data)
    {
        if (data == null) return;

        if (!essenceCounter.ContainsKey(data))
        {
            Debug.Log("Not found this upgrade data " + data.displayName);
            return;
        }

        essenceCounter[data]++;
        Debug.Log($"Подобрано: {data.name}. Всего: {essenceCounter[data]}");

        OnInventoryChanged?.Invoke();
        GameEvents.RaiseEssencePicked();
    }

    public void GetUpgrade(UpgradeData data)
    {
        if (data == null) return;

        if (!upgradesCounter.ContainsKey(data))
        {
            Debug.Log("Not found this upgrade data " + data.displayName);
            return;
        }

        upgradesCounter[data]++;
        Debug.Log($"Получено: {data.name}. Всего: {upgradesCounter[data]}");

        OnInventoryChanged?.Invoke();
    }

    public void ReturnUpgrades(List<UpgradeData> updates)
    {
        foreach(UpgradeData up in updates)
        {
            GetUpgrade(up);
        }
    }

    public void SpendUpgrade(UpgradeData data)
    {
        if (data == null) return;

        if (!upgradesCounter.ContainsKey(data))
        {
            Debug.Log("Not found this upgrade data " + data.displayName);
            return;
        }

        upgradesCounter[data]--;
        Debug.Log($"Потрачено: {data.name}. Всего: {upgradesCounter[data]}");

        OnInventoryChanged?.Invoke();
    }
    public void SpendEssence(EssenceData data)
    {
        if (data == null) return;

        if (!essenceCounter.ContainsKey(data))
        {
            Debug.Log("Not found this essence data " + data.displayName);
            return;
        }

        essenceCounter[data]--;
        Debug.Log($"Потрачено: {data.name}. Всего: {essenceCounter[data]}");

        OnInventoryChanged?.Invoke();
    }

    public bool CanAfford(TowerData data)
    {
        if (data == null) return false;
        if (data.buildCost == null || data.buildCost.Length == 0)
        {
            Debug.LogError($"У башни '{data.name}' не задана стоимость постройки.", data);
            return false;
        }

        var required = new Dictionary<EssenceData, int>();
        foreach (var cost in data.buildCost)
        {
            if (cost.amount < 0)
            {
                Debug.LogError($"Некорректная стоимость постройки башни '{data.name}'.", data);
                return false;
            }

            if (cost.amount == 0) continue;
            if (cost.essence == null)
            {
                Debug.LogError($"Некорректная стоимость постройки башни '{data.name}'.", data);
                return false;
            }

            required.TryGetValue(cost.essence, out int amount);
            required[cost.essence] = amount + cost.amount;
        }

        if (required.Count == 0)
        {
            Debug.LogError($"Стоимость постройки башни '{data.name}' не может быть нулевой.", data);
            return false;
        }

        foreach (var cost in required)
        {
            if (!essenceCounter.TryGetValue(cost.Key, out int available))
            {
                Debug.LogError($"Эссенция '{cost.Key.name}' не зарегистрирована в инвентаре.");
                return false;
            }

            if (available < cost.Value) return false;
        }

        return true;
    }

    public bool TrySpendEssence(TowerData data)
    {
        if (!CanAfford(data)) return false;

        foreach (var cost in data.buildCost)
        {
            if (cost.amount == 0) continue;

            essenceCounter[cost.essence] -= cost.amount;
            Debug.Log($"Потрачено: {cost.amount} эссенции '{cost.essence.displayName}'. Осталось: {essenceCounter[cost.essence]}");
        }

        OnInventoryChanged?.Invoke();
        return true;
    }

    public bool TrySpendEssence(UpgradeData data)
    {
        foreach(var cost in data.cost)
        {
            if (cost.amount > essenceCounter[cost.essence])
            {
                Debug.Log("Нет деняк");
                return false;
            }
        }
        foreach(var cost in data.cost)
        {
            for(int i = 0; i < cost.amount; i++)
            {
                SpendEssence(cost.essence);
            }
        }
        return true;
    }
}
