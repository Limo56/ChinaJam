using System.Collections;
using TMPro;
using UnityEngine;

public class HintUI : MonoBehaviour
{
    public static HintUI Instance { get; private set; }

    [Header("Подсказка у прицела")]
    [SerializeField] TMP_Text promptText;
    [SerializeField] CanvasGroup promptGroup;
    [SerializeField] Color availableColor = Color.white;
    [SerializeField] Color unavailableColor = new Color(1f, 1f, 1f, 0.5f);

    [Header("Сообщения")]
    [SerializeField] TMP_Text toastText;
    [SerializeField] CanvasGroup toastGroup;
    [SerializeField] float toastDuration = 2.5f;
    [SerializeField] float fadeTime = 0.25f;

    string lastKey, lastAction;
    bool lastAvailable;
    Coroutine toastRoutine;

    void Awake()
    {
        Instance = this;
        promptGroup.alpha = 0f;
        toastGroup.alpha = 0f;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    /// action = null или пусто: скрыть. available = false: серый текст без клавиши (действие сейчас недоступно).
    public void SetPrompt(string key, string action, bool available)
    {
        if (string.IsNullOrEmpty(action))
        {
            if (lastAction != null) { lastAction = null; promptGroup.alpha = 0f; }
            return;
        }

        // подсказка выставляется каждый кадр: если ничего не изменилось, текст не пересобираем
        if (action == lastAction && key == lastKey && available == lastAvailable) return;
        lastKey = key; lastAction = action; lastAvailable = available;

        promptText.color = available ? availableColor : unavailableColor;
        promptText.text = available ? $"<b>[{key}]</b> {action}" : action;
        promptGroup.alpha = 1f;
    }

    public void ShowToast(string text)
    {
        if (toastRoutine != null) StopCoroutine(toastRoutine);
        toastText.text = text;
        toastRoutine = StartCoroutine(ToastRoutine());
    }

    IEnumerator ToastRoutine()
    {
        yield return Fade(toastGroup.alpha, 1f);

        float t = 0f;
        while (t < toastDuration) { t += Time.unscaledDeltaTime; yield return null; }   // работает и в паузе

        yield return Fade(1f, 0f);
        toastRoutine = null;
    }

    IEnumerator Fade(float from, float to)
    {
        for (float t = 0f; t < fadeTime; t += Time.unscaledDeltaTime)
        {
            toastGroup.alpha = Mathf.Lerp(from, to, t / fadeTime);
            yield return null;
        }
        toastGroup.alpha = to;
    }
}

public static class Hints
{
    public const string NoCraftInCombat = "Во время боя нельзя создавать амулеты";

    public static void Toast(string text) => HintUI.Instance?.ShowToast(text);

    public static void SetPrompt(string key, string action, bool available = true)
        => HintUI.Instance?.SetPrompt(key, action, available);

    public static void ClearPrompt() => HintUI.Instance?.SetPrompt(null, null, true);
}