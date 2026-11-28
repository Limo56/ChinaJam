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
    private InputAction _returnAction;
    private GameStateMachine  _gameStateMachine;
    public static GameStateManager Instance { get; private set; }

    
    private GameStateManager()
    {
        
    }
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        _gameStateMachine = new GameStateMachine();
        _gameStateMachine.ChangeState(new PlayState());

        _returnAction = InputSystem.actions.FindAction("ReturnToPreviousScreen");
        
        _returnAction.performed += onCancelPerformed =>
        {
            _gameStateMachine?.OnCancel();
        };
    }

    public void ChangeState(IGameState next)
    {
        if (_gameStateMachine != null)
        {
            _gameStateMachine.ChangeState(next);
        }
    }
}

public class PauseState : IGameState
{
    public void Enter()
    {
        Time.timeScale = 0.0f;
        Debug.Log("Enter");
        UIManager uiManager = UIManager.Instance;
    
        uiManager.OpenScreen("Pause", false);
    }
    public void Update(float dt)
    {
        
    }

    public void Exit()
    {
        UIManager.Instance?.GoBack();
        Time.timeScale = 1.0f;
    }

    public void OnCancel()
    {
        UIManager uiManager = UIManager.Instance;
        if (uiManager == null)
        {
            return;
        }
        if (uiManager._screenHistory.Peek().screenName == "Pause")
        {
            GameStateManager.Instance.ChangeState(new PlayState());
        }
        else
        {
            UIManager.Instance?.GoBack();   
        }
    }
}

public class PlayState : IGameState
{
    public void Enter()
    {
        
    }
    public void Update(float dt)
    {
        
    }

    public void Exit()
    {
        
    }
    
    public void OnCancel()
    {
        Debug.Log("OnCancel");
        GameStateManager.Instance.ChangeState(new PauseState());
    }
}