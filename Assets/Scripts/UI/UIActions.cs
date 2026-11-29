using UnityEngine;

public class UIActions : MonoBehaviour
{
    public void Resume() => GameStateManager.Instance.Resume();

    public void Back() { Debug.Log("Back"); GameStateManager.Instance.Back(); }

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