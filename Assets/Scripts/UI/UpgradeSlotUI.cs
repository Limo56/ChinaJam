using UnityEngine;
using UnityEngine.UI;
using TMPro; 

public class UpgradeSlotUI : MonoBehaviour
{
    [Header("Data")]
    public UpgradeData data;

    [Header("UI Components")]
    public Image iconImage;
    public TextMeshProUGUI displayNameText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI cost1Text;
    public TextMeshProUGUI cost2Text;
    public TextMeshProUGUI cost3Text;
    public GameObject outline;

    private void Awake()
    {
        if (data == null) return; // Защита от ошибки, если data не назначена

        iconImage.sprite = data.icon;
        displayNameText.text = data.displayName;
        descriptionText.text = data.describtion;

        // Переводим числа (int) в текст через .ToString()
        cost1Text.text = data.cost[0].amount.ToString();
        cost2Text.text = data.cost[1].amount.ToString();
        cost3Text.text = data.cost[2].amount.ToString();
    }
}
