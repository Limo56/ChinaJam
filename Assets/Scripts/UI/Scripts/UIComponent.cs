using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class UIComponent : MonoBehaviour
{
    private CanvasGroup _canvasGroup;
    private InputAction _returnAction;
    private UIManager _UIManager;
    
    private CanvasGroup CanvasGroup
    {
        get
        {
            if (_canvasGroup == null)
                _canvasGroup = GetComponent<CanvasGroup>();
            return _canvasGroup;
        }
    }

    public void Open()
    {
        Debug.Log("Open UI Component");
        gameObject.SetActive(true);
        CanvasGroup.alpha = 1f;
        CanvasGroup.interactable = true;
        CanvasGroup.blocksRaycasts = true;
    }

    public void Close()
    {
        CanvasGroup.alpha = 0f;
        CanvasGroup.interactable = false;
        CanvasGroup.blocksRaycasts = false;
        gameObject.SetActive(false);
    }
}
