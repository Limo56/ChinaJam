using UnityEngine;

public class ContextHints : MonoBehaviour
{
    void OnEnable()  => GameFlow.PhaseChanged += OnPhase;
    void OnDisable() => GameFlow.PhaseChanged -= OnPhase;

    void OnPhase(GamePhase phase)
    {
        if (phase == GamePhase.Combat)
            Once("hint.firstCombat", "Бой! Ты наблюдаешь с площадки. Враги идут к ней: не дай её сломать");
        else if (phase == GamePhase.Prep && GameFlow.RoundIndex > 0)
            Once("hint.firstPrepAfterCombat", "Подбери эссенцию, выпавшую из врагов, и усиль башни");
    }

    static void Once(string key, string text)
    {
        if (PlayerPrefs.GetInt(key, 0) == 1) return;
        PlayerPrefs.SetInt(key, 1);
        Hints.Toast(text);
    }
}