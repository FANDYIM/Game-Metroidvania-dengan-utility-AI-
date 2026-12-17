using UnityEngine;
using UnityEngine.InputSystem;

public class DebugSpawnMenu : MonoBehaviour
{
    [SerializeField] private GameObject debugMenuPanel;
    private EnemySpawner enemySpawner;

    [Header("Spawn Settings")]
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform player;
    [SerializeField] private Vector2 spawnOffset = new Vector2(3f, 0f);
    [SerializeField] private KeyCode toggleKey = KeyCode.F1;

    private bool showMenu;

    private void Update()
    {
    if (Keyboard.current != null &&
        Keyboard.current.f1Key.wasPressedThisFrame)
    {
        debugMenuPanel.SetActive(!debugMenuPanel.activeSelf);
    }
    }

    public void SpawnRobot()
    {
        enemySpawner.SpawnRobot();

    }

    public void SpawnBot()
    {
        enemySpawner.SpawnBot();
    }

    public void CloseMenu()
    {
        debugMenuPanel.SetActive(false);
    }

    private void Spawn(GameObject prefab)
    {
        if (prefab == null)
        {
            Debug.LogWarning("DebugSpawnMenu: Prefab belum diisi di Inspector.");
            return;
        }

        Instantiate(prefab, GetSpawnPosition(), Quaternion.identity);
    }

    private Vector3 GetSpawnPosition()
    {
        if (spawnPoint != null)
            return spawnPoint.position;

        if (player != null)
            return player.position + (Vector3)spawnOffset;

        return transform.position + (Vector3)spawnOffset;
    }
}
