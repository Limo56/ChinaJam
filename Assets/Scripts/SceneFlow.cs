using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneFlow
{
    public const string MainMenuScene = "MainMenuScene";
    public const string GameScene = "SampleScene";

    static LevelData selectedLevel;
    public static bool IsTutorialRun { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        selectedLevel = null;
        IsTutorialRun = false;
    }

    public static void StartNewGame(LevelData level) => LoadGame(level, false);
    public static void StartTutorial(LevelData level) => LoadGame(level, true);

    public static LevelData ConsumeSelectedLevel()
    {
        LevelData level = selectedLevel;
        selectedLevel = null;
        return level;
    }

    public static void ToMainMenu()
    {
        selectedLevel = null;
        IsTutorialRun = false;
        Load(MainMenuScene);
    }

    static void LoadGame(LevelData level, bool tutorial)
    {
        if (level == null)
        {
            Debug.LogError("Не назначены данные загружаемого уровня.");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(GameScene))
        {
            Debug.LogError($"Сцена '{GameScene}' не найдена. Добавь её в Build Profiles (Scene List) и проверь имя.");
            return;
        }

        selectedLevel = level;
        IsTutorialRun = tutorial;
        ResetSessionState();
        SceneManager.LoadScene(GameScene);
    }

    static void Load(string sceneName)
    {
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"Сцена '{sceneName}' не найдена. Добавь её в Build Profiles (Scene List) и проверь имя.");
            return;
        }

        ResetSessionState();
        SceneManager.LoadScene(sceneName);
    }

    static void ResetSessionState()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        InputMode.ClearAll();
        EnemyRegistry.Clear();
    }
}