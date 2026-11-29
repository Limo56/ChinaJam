using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputModeController : MonoBehaviour
{
    [Header("Ввод")]
    [SerializeField] string[] gameplayMaps = { "Player" };                 // карты, которые выключаются в UI
    [SerializeField] string[] alwaysEnabledActions = { "ReturnToPreviousScreen" };   // эти работают всегда

    [Header("Компоненты")]
    [SerializeField] Behaviour[] disableInUI;       // Cinemachine Input Axis Controller, скрипты движения

    void OnEnable()
    {
        InputMode.Changed += Apply;
        Apply(InputMode.IsUI);
    }

    void OnDisable() => InputMode.Changed -= Apply;

    // при возврате в окно игры Unity мог сбросить блокировку курсора
    void OnApplicationFocus(bool focus)
    {
        if (focus) ApplyCursor(InputMode.IsUI);
    }

    void Apply(bool ui)
    {
        ApplyCursor(ui);

        var actions = InputSystem.actions;
        if (actions != null)
        {
            foreach (var mapName in gameplayMaps)
            {
                var map = actions.FindActionMap(mapName, false);
                if (map == null) continue;
                if (ui) map.Disable(); else map.Enable();
            }
            // кнопка «назад» должна работать и в паузе, даже если лежит в игровой карте
            foreach (var actionName in alwaysEnabledActions)
                actions.FindAction(actionName, false)?.Enable();
        }

        foreach (var b in disableInUI)
            if (b != null) b.enabled = !ui;

        if (isActiveAndEnabled) StartCoroutine(ReapplyNextFrame());
    }

    // в редакторе Esc снимает блокировку курсора сам, поэтому повторяем на следующем кадре
    IEnumerator ReapplyNextFrame()
    {
        yield return null;
        ApplyCursor(InputMode.IsUI);
    }

    static void ApplyCursor(bool ui)
    {
        Cursor.lockState = ui ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = ui;
    }
}