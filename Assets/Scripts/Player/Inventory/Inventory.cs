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
