using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] private GameObject robotPrefab;
    [SerializeField] private GameObject botPrefab;

    [Header("Spawn")]
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform player;
    [SerializeField] private Vector2 spawnOffset = new Vector2(3,0);

    public void SpawnRobot()
    {
        Spawn(robotPrefab);
    }

    public void SpawnBot()
    {
        Spawn(botPrefab);
    }

    private void Spawn(GameObject prefab)
    {
        if(prefab == null)
        {
            Debug.LogWarning("Prefab belum diisi.");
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