using UnityEngine;

public class UIActions : MonoBehaviour
{
    [SerializeField] private LevelData mainLevel;
    [SerializeField] private LevelData tutorialLevel;

    public void Resume() => GameStateManager.Instance.Resume();
    public void StartGame() => SceneFlow.StartNewGame(mainLevel);
    public void StartTutorial() => SceneFlow.StartTutorial(tutorialLevel);
    public void ToMainMenu() => SceneFlow.ToMainMenu();

    public void Back()
    {
        if (GameStateManager.Instance != null) GameStateManager.Instance.Back();
        else UIManager.Instance.GoBack();               // в главном меню состояний нет
    }
    public void OpenScreen(string screenName) => UIManager.Instance.OpenScreen(screenName, false);

    public void ReplaceScreen(string screenName) => UIManager.Instance.OpenScreen(screenName, true);

    public void Quit()
    {
        Time.timeScale = 1f;
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #else
                Application.Quit();
        #endif
    }
}