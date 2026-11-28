using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class OpenScreenButtonHandler : MonoBehaviour
{
    [SerializeField] private string targetScreenName;
    [SerializeField] private bool closePreviousScreen;

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() =>
        {
            if (UIManager.Instance != null)
            {
                UIManager.Instance.OpenScreen(targetScreenName,  closePreviousScreen);
            }
        });
    }
}