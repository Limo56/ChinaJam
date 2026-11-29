using System.Collections.Generic;
using NUnit.Framework.Internal;
using UnityEngine;
using TMPro;
using System;
using UnityEngine.UI;

public class UpgradeSelector : MonoBehaviour
{
    [SerializeField] List<UpgradeSlotUI> slots;
    [Serializable]
    public struct EssenceDisplay
    {
        public EssenceData data;
        public TextMeshProUGUI countText;
    }

    [SerializeField] private List<EssenceDisplay> essenceDisplays;
    [Serializable]
    public struct UpgradeDisplay
    {
        public UpgradeData data;
        public TextMeshProUGUI countText;
        public Image image;
    }
    [SerializeField] private List<UpgradeDisplay> upgradeDisplays;

    [SerializeField] private PlayerInteraction playerInteraction;
    UpgradeSlotUI activeSlot;

    private void OnEnable()
    {
        Debug.Log("Объект стал активным в иерархии");
        activeSlot = null;
        playerInteraction.inventory.OnInventoryChanged += UpdateUI;
        UpdateUI();
    }
    private void OnDisable()
    {
        if(activeSlot != null)
        {
            activeSlot.outline.SetActive(false);
        }
        
        playerInteraction.inventory.OnInventoryChanged -= UpdateUI;
    }
    public void SetActiveSlot(int slotIndex)
    {
        if(activeSlot != null)
        {
            activeSlot.outline.SetActive(false);
        }
        activeSlot = slots[slotIndex];
        activeSlot.outline.SetActive(true);
    }
    public void Craft()
    {
        Debug.Log("Craft");
        if (GameFlow.Phase != GamePhase.Prep)
        {
            Hints.Toast(Hints.NoCraftInCombat);
            return;
        }

        UpgradeData data = activeSlot.data;
        Debug.Log("Craft2");

        if (!playerInteraction.inventory.TrySpendEssence(data))
        {
            Hints.Toast("Не хватает эссенции");
            return;
        }

        playerInteraction.inventory.GetUpgrade(data);
        GameEvents.RaiseAmuletCrafted();
    }

    public void UpdateUI()
    {
        if (playerInteraction == null || playerInteraction.inventory == null) return;

        var essCounter = playerInteraction.inventory.essenceCounter;

        foreach (var display in essenceDisplays)
        {
            int amount = essCounter.TryGetValue(display.data, out int value) ? value : 0;
            display.countText.text = amount.ToString();
        }

        var upCounter = playerInteraction.inventory.upgradesCounter;

        foreach (var display in upgradeDisplays)
        {
            int amount = upCounter.TryGetValue(display.data, out int value) ? value : 0;
            display.countText.text = amount.ToString();
            display.image.sprite = display.data.icon;
        }
    }
}
