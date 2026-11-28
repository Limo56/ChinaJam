using UnityEngine;

public class UIActions : MonoBehaviour
{
    // вернуться в игру (закрыть окно + снять паузу)
    public void Resume() => GameStateManager.Instance.Resume();

    // «Назад» / «Закрыть»: поведение как у Esc
    public void Back() => GameStateManager.Instance.Back();

    // открыть окно поверх текущего (Pause → Settings)
    public void OpenScreen(string screenName) => UIManager.Instance.OpenScreen(screenName, false);

    // заменить текущее окно другим, без возврата
    public void ReplaceScreen(string screenName) => UIManager.Instance.OpenScreen(screenName, true);

    public void Quit()
    {
        Time.timeScale = 1f;                             // чтобы пауза не осталась после выхода в редакторе
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #else
                Application.Quit();
        #endif
    }
}