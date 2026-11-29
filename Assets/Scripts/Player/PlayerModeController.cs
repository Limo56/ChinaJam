using System.Collections;
using UnityEngine;

public class PlayerModeController : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] CharacterController controller;
    [SerializeField] MonoBehaviour[] gameplayScripts;   // ввод, движение, подбор лута
    [SerializeField] Transform fieldSpot;               // где появляемся в Прокачке
    [SerializeField] Transform combatSpot;
    //[SerializeField] GameObject prepCamera, combatCamera;
    //[SerializeField] ScreenFader fader;

    void OnEnable()  => GameFlow.PhaseChanged += OnPhase;
    void OnDisable() => GameFlow.PhaseChanged -= OnPhase;

    void OnPhase(GamePhase p)
    {
        if (p == GamePhase.Prep || p == GamePhase.Combat) StartCoroutine(Switch(p));
    }

    IEnumerator Switch(GamePhase p)
    {
        bool prep = p == GamePhase.Prep;

        yield return 1f; //fader.FadeOut();

        Transform spot = prep ? fieldSpot : combatSpot;
        controller.enabled = false;                     // иначе CharacterController сбросит позицию
        player.SetPositionAndRotation(spot.position, spot.rotation);
        controller.enabled = true;

        foreach (var s in gameplayScripts) s.enabled = prep;
        //prepCamera.SetActive(prep);
        //combatCamera.SetActive(!prep);

        yield return 1f; //fader.FadeIn();
    }
}