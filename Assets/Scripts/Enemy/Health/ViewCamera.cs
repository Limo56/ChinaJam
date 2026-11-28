using UnityEngine;

public static class ViewCamera
{
    static Camera explicitCam;
    static Camera cached;
    static float nextCheck;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset() { explicitCam = cached = null; nextCheck = 0f; }

    /// Явно указать камеру игрока (надёжнее всего).
    public static void Set(Camera cam) { explicitCam = cam; cached = null; }

    public static Camera Current
    {
        get
        {
            if (explicitCam != null && explicitCam.isActiveAndEnabled) return explicitCam;

            if (cached != null && cached.isActiveAndEnabled && Time.unscaledTime < nextCheck)
                return cached;

            nextCheck = Time.unscaledTime + 0.5f;    // раз в полсекунды перепроверяем (камеры могут меняться)
            cached = Find();
            return cached;
        }
    }

    static Camera Find()
    {
        var main = Camera.main;                      // включённая камера с тегом MainCamera
        if (main != null) return main;

        Camera best = null;
        foreach (var c in Camera.allCameras)         // только включённые
        {
            if (c.targetTexture != null) continue;   // камеры, рисующие в текстуру, пропускаем
            if (best == null || c.depth > best.depth) best = c;
        }
        return best;
    }
}