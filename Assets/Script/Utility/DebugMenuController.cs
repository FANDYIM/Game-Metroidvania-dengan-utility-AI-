using UnityEngine;
using UnityEngine.InputSystem;

public class DebugMenuController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject debugMenuPanel;

    [Header("Reference")]
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private DebugCommand debugCommand;

    private void Start()
    {
        debugMenuPanel.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.f1Key.wasPressedThisFrame)
        {
            ToggleMenu();
        }
    }

    public void ToggleMenu()
    {
        debugMenuPanel.SetActive(!debugMenuPanel.activeSelf);
    }

    public void CloseMenu()
    {
        debugMenuPanel.SetActive(false);
    }

    // Enemy

    public void SpawnRobot()
    {
        enemySpawner.SpawnRobot();
    }

    public void SpawnBot()
    {
        enemySpawner.SpawnBot();
    }

    // Debug Command

    public void TogglePauseAI()
    {
        if (debugCommand != null)
            debugCommand.TogglePauseAI();
    }

    public void ToggleGizmo()
    {
        if (debugCommand != null)
            debugCommand.ToggleGizmo();
    }

    public void DeleteAllEnemy()
    {
        if (debugCommand != null)
            debugCommand.DeleteAllEnemy();
    }

    public void ResetScene()
    {
        if (debugCommand != null)
            debugCommand.ResetScene();
    }
}