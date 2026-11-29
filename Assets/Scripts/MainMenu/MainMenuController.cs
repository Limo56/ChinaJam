using UnityEngine;
using UnityEngine.InputSystem;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] string rootScreen = "MainMenu";

    InputAction back;

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        back = InputSystem.actions.FindAction("ReturnToPreviousScreen");
        if (back != null)
        {
            back.Enable();
            back.performed += OnBack;
        }
    }

    void OnDestroy()
    {
        if (back != null) back.performed -= OnBack;
    }

    void OnBack(InputAction.CallbackContext _)
    {
        var ui = UIManager.Instance;
        if (ui != null && ui.CurrentScreenName != rootScreen) ui.GoBack();
    }
}