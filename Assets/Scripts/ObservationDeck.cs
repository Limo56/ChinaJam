using UnityEngine;

[RequireComponent(typeof(Health))]
public class ObservationDeck : MonoBehaviour
{
    public static ObservationDeck Instance { get; private set; }

    public float maxHp = 500f;
    public Transform viewpoint;            // сюда телепортируется игрок в бою
    public Health Health { get; private set; }

    void Awake()
    {
        Instance = this;
        Health = GetComponent<Health>();
        Health.Init(maxHp);                // на HUD полоску хп подвесим через OnChanged
        //Health.OnDied += OnDied;
    }

    // void OnDied()
    // {
    //     Debug.Log("Deck_Death");
    //     GamePhase.Defeat();
    // }
}
