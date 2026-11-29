using System;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class ScreenData
{
    public string screenName;
    public UIComponent screen;

    public ScreenData(UIComponent screen, string screenName)
    {
        this.screenName = screenName;
        this.screen = screen;
    }

    public ScreenData()
    {
        
    }
}

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }
    public static Camera ActiveCamera { get; private set; }
    public string CurrentScreenName => _screenHistory.Count > 0 ? _screenHistory.Peek().screenName : null;
    private UIManager()
    {
        
    }
    
    public static void Initialize(Camera camera)
    {
        ActiveCamera =  camera;
    }
    
    [SerializeField] private UIComponent initialScreen;
    [SerializeField] private List<ScreenData> screens;
    private Dictionary<string, UIComponent> _allScreens = new Dictionary<string, UIComponent>();
    public Stack<ScreenData> _screenHistory { get; private set; } = new Stack<ScreenData>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        foreach (var entry in screens)
        {
            if (entry ==  null)
            {
                continue;
            }
            
            if (!string.IsNullOrEmpty(entry.screenName) && entry.screen != null)
            {
                _allScreens[entry.screenName] = entry.screen;
            }
        }

        foreach (var screen in FindObjectsByType<UIComponent>(
            FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            _allScreens.TryAdd(screen.gameObject.name, screen);
        }
    }

    private void Start()
    {
        foreach (var screen in _allScreens)
        {
            if (screen.Value == null)
            {
                continue;
            }
            
            if (screen.Value == initialScreen)
            {
                OpenScreen(screen.Key);
            }
            else
            {
                screen.Value.Close();
            }
        }
    }

    public void OpenScreen(String targetScreenName, bool closePreviousScreen = false)
    {
        if (!_allScreens.TryGetValue(targetScreenName, out var targetScreen))
        {
            Debug.Log("Not found screen: " + targetScreenName);
            return;
        }

        if (_screenHistory.Count > 0 && closePreviousScreen)
        {
            _screenHistory.Pop().screen.Close();
        }

        targetScreen.Open();
        _screenHistory.Push(new ScreenData(targetScreen, targetScreenName));
    }
    
    public void GoBack()
    {
        if (_screenHistory.Count <= 1)
        {
            return;
        }

        _screenHistory.Pop().screen.Close();
        _screenHistory.Peek().screen.Open();
    }
    
    
    public void ReturnToRoot()
    {
        while (_screenHistory.Count > 1)
        {
            _screenHistory.Pop().screen.Close();
        }

        if (_screenHistory.Count == 1)
        {
            _screenHistory.Peek().screen.Open();
        }
    }
}
