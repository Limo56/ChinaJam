using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Timeline;

public interface IGameState
{
    void Enter();
    void Update(float dt);
    void Exit();
    void OnCancel();
}

public class GameStateMachine
{
    private IGameState _currentState;
    public IGameState Current => _currentState;
    public void ChangeState(IGameState next)
    {
        if (_currentState == next)
        {
            return;
        }

        _currentState?.Exit();
        _currentState = next;
        _currentState?.Enter();
    }

    public void Update(float dt)
    {
        _currentState?.Update(dt);
    }
    
    public void OnCancel()
    {
        _currentState?.OnCancel();
    }
}

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }

    [SerializeField] string craftingScreen = "Crafting";
    [SerializeField] string victoryScreen = "Victory";
    [SerializeField] string defeatScreen = "Defeat";

    GameStateMachine machine;
    InputAction returnAction, craftAction;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    void Start()
    {
        machine = new GameStateMachine();
        machine.ChangeState(new PlayState());

        returnAction = InputSystem.actions.FindAction("ReturnToPreviousScreen");
        if (returnAction != null) returnAction.performed += OnReturn;

        craftAction = InputSystem.actions.FindAction("OpenCrafting");
        if (craftAction != null) craftAction.performed += OnCraft;
        else Debug.LogWarning("Действие 'OpenCrafting' не найдено в Input Actions");

        GameFlow.PhaseChanged += OnGamePhase;
    }

    void OnDestroy()
    {
        GameFlow.PhaseChanged -= OnGamePhase;
        if (returnAction != null) returnAction.performed -= OnReturn;
        if (craftAction != null) craftAction.performed -= OnCraft;
        if (Instance == this) Instance = null;
    }

    void OnReturn(InputAction.CallbackContext _) => machine?.OnCancel();

    void OnCraft(InputAction.CallbackContext _)
    {
        if (machine.Current is MenuState menu && menu.RootScreen == craftingScreen) { Resume(); return; }
        if (machine.Current is not PlayState) return;

        if (GameFlow.Phase == GamePhase.Combat)
        {
            Hints.Toast(Hints.NoCraftInCombat);
            return;
        }
        if (GameFlow.Phase != GamePhase.Prep) return;
        
        OpenMenu(craftingScreen);
    }
    void OnGamePhase(GamePhase phase)
    {
        if (phase == GamePhase.Victory)
        {
            AudioManager.SetCraftingMode(false);
            machine?.ChangeState(new EndState(victoryScreen));
        }
        else if (phase == GamePhase.Defeat)
        {
            AudioManager.SetCraftingMode(false);
            machine?.ChangeState(new EndState(defeatScreen));
        }
    }

    public void OpenMenu(string screenName)
    {
        machine?.ChangeState(new MenuState(screenName));
        AudioManager.SetCraftingMode(screenName == craftingScreen);
    }

    public void Resume()
    {
        machine?.ChangeState(new PlayState());
        AudioManager.SetCraftingMode(false);
    }
    public void Back() => machine?.OnCancel();                   // тот же путь, что и у Esc
}
public class PlayState : IGameState
{
    public void Enter() { }
    public void Update(float dt) { }
    public void Exit() { }

    public void OnCancel() => GameStateManager.Instance.OpenMenu("Pause");
}

public class MenuState : IGameState
{
    public string RootScreen { get; }

    public MenuState(string rootScreen) { RootScreen = rootScreen; }

    public void Enter()
    {
        Time.timeScale = 0f;
        InputMode.Block(this);                          // курсор виден, игровой ввод выключен
        UIManager.Instance.OpenScreen(RootScreen, false);
    }

    public void Update(float dt) { }

    public void Exit()
    {
        UIManager.Instance?.ReturnToRoot();             // закрывает всё поверх HUD: Pause, Settings и т.д.
        InputMode.Unblock(this);
        Time.timeScale = 1f;
    }

    // Esc и кнопки «Назад»/«Закрыть»
    public void OnCancel()
    {
        var ui = UIManager.Instance;
        if (ui == null) return;

        if (ui.CurrentScreenName == RootScreen)
            GameStateManager.Instance.Resume();         // мы в самом окне паузы/крафта: возвращаемся в игру
        else
            ui.GoBack();                                // мы в Settings поверх паузы: назад в Pause
    }
}
public class EndState : IGameState
{
    readonly string screen;

    public EndState(string screenName) { screen = screenName; }

    public void Enter()
    {
        Time.timeScale = 0f;
        InputMode.Block(this);
        UIManager.Instance.OpenScreen(screen, false);
    }

    public void Update(float dt) { }

    public void Exit()
    {
        InputMode.Unblock(this);
        Time.timeScale = 1f;
    }

    public void OnCancel() { }
}