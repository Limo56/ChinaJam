using System.Collections.Generic;
using NUnit.Framework.Internal;
using UnityEngine;
using TMPro;
using System;
using UnityEngine.UI;

public class HUDSelector : MonoBehaviour
{
    [SerializeField] List<GameObject> slots;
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

    private void OnEnable()
    {
        playerInteraction.OnSelectUpgradeChange += UpdateUI;
        playerInteraction.inventory.OnInventoryChanged += UpdateUI;
        UpdateUI();
    }
    private void OnDisable()
    {
        playerInteraction.OnSelectUpgradeChange -= UpdateUI;
        playerInteraction.inventory.OnInventoryChanged -= UpdateUI;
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
        foreach(var slot in slots)
        {
            slot.SetActive(false);
        }
        slots[playerInteraction.currentSlot].SetActive(true);
    }
}
