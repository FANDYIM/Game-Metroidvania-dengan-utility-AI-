using UnityEngine;

public class DebugSettings : MonoBehaviour
{
    public static DebugSettings Instance;

    public bool Pause = false;
    public bool ShowGizmo = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
}
