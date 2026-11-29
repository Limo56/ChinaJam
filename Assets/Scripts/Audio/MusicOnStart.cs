using UnityEngine;

public class MusicOnStart : MonoBehaviour
{
    [SerializeField] MusicTrack track = MusicTrack.MainMenu;

    void Start() => AudioManager.SetMusic(track);
}