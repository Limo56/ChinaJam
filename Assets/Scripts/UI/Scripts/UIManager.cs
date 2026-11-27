using UnityEngine;

public class UIManager
{
    public static UIManager Instance { get; private set; }
    public static Camera ActiveCamera { get; private set; }
    private UIManager()
    {
        
    }
    
    public static void Initialize(Camera camera)
    {
        Instance = new UIManager();
        ActiveCamera =  camera;
    }
    
    
}
