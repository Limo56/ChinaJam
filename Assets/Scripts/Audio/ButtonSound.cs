using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonSound : MonoBehaviour
{
    [SerializeField] SoundData click;        // пусто = общий звук клика

    Button button;

    void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(() => AudioManager.PlayUI(click != null ? click : AudioManager.DefaultClick));
    }
}