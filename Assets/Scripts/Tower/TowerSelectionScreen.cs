using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TowerSelectionScreen : MonoBehaviour
{
    const string ScreenName = "ChooseOption";
    const float SelectionOutlinePadding = 7f;
    static readonly Color SelectedBorderColor = new(1f, 0.66342616f, 0f, 1f);
    static TowerSelectionScreen instance;

    [SerializeField] TowerData[] towerOptions;

    public static TowerSelectionScreen Instance
    {
        get
        {
            if (instance == null)
                instance = FindFirstObjectByType<TowerSelectionScreen>(FindObjectsInactive.Include);
            return instance;
        }
    }

    readonly Button[] optionButtons = new Button[3];
    readonly GameObject[] optionOutlines = new GameObject[3];
    Button closeButton;
    Button confirmButton;
    TowerPoint targetPoint;
    Inventory inventory;
    int selectedOption = -1;
    bool configured;
    bool initialized;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetInstance() => instance = null;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Debug.LogError("В сцене найдено несколько экранов выбора башни.", this);
            enabled = false;
            return;
        }

        instance = this;
        Initialize();
    }

    void OnDestroy()
    {
        ClearContext();
        if (instance == this) instance = null;
    }

    void OnDisable() => ClearContext();

    public void OpenFor(TowerPoint point, Inventory playerInventory)
    {
        if (!initialized)
        {
            instance = this;
            Initialize();
        }

        if (!configured)
        {
            Debug.LogError("Экран выбора башни настроен некорректно.", this);
            return;
        }

        if (point == null || point.HasTower || playerInventory == null)
        {
            Debug.LogError("Для выбора башни нужен свободный постамент и инвентарь.", this);
            return;
        }

        if (towerOptions == null || towerOptions.Length != optionButtons.Length)
        {
            Debug.LogError("В ChooseOption должны быть назначены ровно три башни.", this);
            return;
        }

        foreach (var option in towerOptions)
        {
            if (option == null)
            {
                Debug.LogError("В ChooseOption не назначена одна из трёх башен.", this);
                return;
            }
        }

        targetPoint = point;
        inventory = playerInventory;
        selectedOption = -1;
        inventory.OnInventoryChanged += Refresh;
        Refresh();

        var gameState = GameStateManager.Instance;
        if (gameState == null)
        {
            Debug.LogError("Не найден GameStateManager.", this);
            ClearContext();
            return;
        }

        gameState.OpenMenu(ScreenName);
        if (UIManager.Instance == null || UIManager.Instance.CurrentScreenName != ScreenName)
        {
            gameState.Resume();
            ClearContext();
            Debug.LogError($"Экран '{ScreenName}' не зарегистрирован в UIManager.", this);
            return;
        }
    }

    void Initialize()
    {
        if (initialized) return;
        initialized = true;
        configured = ConfigureButtons();
    }

    bool ConfigureButtons()
    {
        var cardContainer = FindDescendant(transform, "CraftSlots");
        if (cardContainer == null || cardContainer.childCount != optionButtons.Length)
        {
            Debug.LogError("В ChooseOption должны быть три карточки внутри CraftSlots.", this);
            return false;
        }

        for (int i = 0; i < optionButtons.Length; i++)
        {
            var card = cardContainer.GetChild(i);
            optionButtons[i] = EnsureButton(card);
            if (optionButtons[i] == null) return false;
            optionOutlines[i] = CreateSelectionOutline(card);

            int optionIndex = i;
            optionButtons[i].onClick.AddListener(() => SelectOption(optionIndex));
        }

        var closeTarget = FindDescendant(transform, "Esc");
        var confirmTarget = FindDescendant(transform, "Button");
        if (closeTarget == null || confirmTarget == null)
        {
            Debug.LogError("В ChooseOption не найдены кнопки закрытия и выбора.", this);
            return false;
        }

        closeButton = EnsureButton(closeTarget);
        confirmButton = EnsureButton(confirmTarget);
        if (closeButton == null || confirmButton == null) return false;
        closeButton.onClick.AddListener(Close);
        confirmButton.onClick.AddListener(Confirm);
        confirmButton.interactable = false;
        return true;
    }

    void Refresh()
    {
        if (inventory == null) return;

        for (int i = 0; i < optionButtons.Length; i++)
        {
            UpdateCard(i, towerOptions[i]);
        }

        UpdateEssenceCounts();
        UpdateSelection();
    }

    void UpdateCard(int index, TowerData data)
    {
        var card = optionButtons[index].transform;
        var nameText = FindDescendant(card, "Name")?.GetComponent<TMP_Text>();
        if (nameText != null)
            nameText.text = string.IsNullOrWhiteSpace(data.displayName) ? data.name : data.displayName;

        var descriptionText = FindDescendant(card, "Description")?.GetComponent<TMP_Text>();
        if (descriptionText != null) descriptionText.text = data.describtion ?? string.Empty;

        var icon = FindDirectChild(card, "Image")?.GetComponent<Image>();
        if (icon != null && data.icon != null) icon.sprite = data.icon;

        var costContainer = FindDescendant(card, "SubSlots");
        if (costContainer == null)
        {
            Debug.LogError($"У карточки башни '{data.name}' отсутствуют слоты стоимости.", card);
            return;
        }

        var costs = data.buildCost ?? Array.Empty<TowerData.EssenceCost>();
        if (costs.Length > costContainer.childCount)
        {
            Debug.LogError($"Для башни '{data.name}' в карточке не хватает слотов стоимости.", data);
        }

        for (int i = 0; i < costContainer.childCount; i++)
        {
            var costSlot = costContainer.GetChild(i);
            bool hasCost = i < costs.Length && costs[i].essence != null;
            costSlot.gameObject.SetActive(hasCost);
            if (!hasCost) continue;

            var amountText = FindDescendant(costSlot, "Amount")?.GetComponent<TMP_Text>();
            if (amountText != null) amountText.text = costs[i].amount.ToString();

            var essenceColor = FindDescendant(costSlot, "Color")?.GetComponent<Image>();
            if (essenceColor != null) essenceColor.color = Color.white;
        }
    }

    void UpdateEssenceCounts()
    {
        var essenceContainer = FindDescendant(transform, "Essences");
        if (essenceContainer == null) return;

        var essences = new List<EssenceData>(inventory.essenceCounter.Keys);
        essences.Sort((left, right) => string.Compare(
            left != null ? left.name : string.Empty,
            right != null ? right.name : string.Empty,
            StringComparison.Ordinal));

        for (int i = 0; i < essenceContainer.childCount; i++)
        {
            var display = essenceContainer.GetChild(i);
            if (i >= essences.Count || essences[i] == null) continue;

            var essence = essences[i];
            var amountText = FindDescendant(display, "Amount")?.GetComponent<TMP_Text>();
            if (amountText != null && inventory.essenceCounter.TryGetValue(essence, out int amount))
                amountText.text = amount.ToString();

            var icon = FindDescendant(display, "Image")?.GetComponent<Image>();
            if (icon != null) icon.color = essence.color;
        }
    }

    void SelectOption(int index)
    {
        selectedOption = index;
        UpdateSelection();

        if (inventory != null && !inventory.CanAfford(towerOptions[index]))
            Hints.Toast("Не хватает эссенции для этой башни");
    }

    void UpdateSelection()
    {
        for (int i = 0; i < optionOutlines.Length; i++)
        {
            if (optionOutlines[i] != null)
                optionOutlines[i].SetActive(i == selectedOption);
        }

        if (confirmButton != null)
        {
            confirmButton.interactable =
                selectedOption >= 0 &&
                inventory != null &&
                targetPoint != null &&
                !targetPoint.HasTower &&
                inventory.CanAfford(towerOptions[selectedOption]);
        }
    }

    static GameObject CreateSelectionOutline(Transform card)
    {
        var outline = new GameObject("SelectionOutline", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        var rect = (RectTransform)outline.transform;
        rect.SetParent(card, false);
        rect.SetAsFirstSibling();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.one * -SelectionOutlinePadding;
        rect.offsetMax = Vector2.one * SelectionOutlinePadding;

        var image = outline.GetComponent<Image>();
        image.color = SelectedBorderColor;
        image.raycastTarget = false;
        outline.SetActive(false);
        return outline;
    }

    void Confirm()
    {
        if (selectedOption < 0 || targetPoint == null || inventory == null) return;

        if (!inventory.CanAfford(towerOptions[selectedOption]))
        {
            Hints.Toast("Не хватает эссенции");
            UpdateSelection();
            return;
        }

        if (!targetPoint.TryBuildTower(towerOptions[selectedOption], inventory))
        {
            Hints.Toast("Не удалось построить башню");
            return;
        }

        var gameState = GameStateManager.Instance;
        if (gameState == null)
        {
            Debug.LogError("Не найден GameStateManager после постройки башни.", this);
            return;
        }

        gameState.Resume();
    }

    void Close()
    {
        if (GameStateManager.Instance == null)
        {
            Debug.LogError("Не найден GameStateManager для закрытия ChooseOption.", this);
            return;
        }

        GameStateManager.Instance.Resume();
    }

    void ClearContext()
    {
        if (inventory != null) inventory.OnInventoryChanged -= Refresh;
        inventory = null;
        targetPoint = null;
        selectedOption = -1;
    }

    static Button EnsureButton(Transform target)
    {
        var button = target.GetComponent<Button>();
        if (button == null) button = target.gameObject.AddComponent<Button>();

        var graphic = FindDescendant(target, "Border")?.GetComponent<Graphic>()
            ?? FindDescendant(target, "Color")?.GetComponent<Graphic>()
            ?? target.GetComponentInChildren<Graphic>(true);

        if (graphic == null)
        {
            Debug.LogError($"У объекта '{target.name}' нет Graphic для кнопки.", target);
            return button;
        }

        button.targetGraphic = graphic;
        return button;
    }

    static Transform FindDescendant(Transform parent, string targetName)
    {
        foreach (Transform child in parent)
        {
            if (child.name == targetName) return child;

            var nested = FindDescendant(child, targetName);
            if (nested != null) return nested;
        }

        return null;
    }

    static Transform FindDirectChild(Transform parent, string targetName)
    {
        foreach (Transform child in parent)
        {
            if (child.name == targetName) return child;
        }

        return null;
    }
}
