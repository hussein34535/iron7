using UnityEngine;

// Dummy SteamManager to prevent "Missing Script" errors in prefabs.
// This project seems to have been ported or uses assets that expect a Steam integration.
public class SteamManager : MonoBehaviour
{
    private static SteamManager _instance;
    public static bool Initialized { get { return false; } }

    void Awake()
    {
        if (_instance != null)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
