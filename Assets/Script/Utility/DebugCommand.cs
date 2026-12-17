using UnityEngine;
using UnityEngine.SceneManagement;

public class DebugCommand : MonoBehaviour
{
    [Header("Enemy Tag")]
    [SerializeField] private string enemyTag = "Enemy";


    public void TogglePauseAI()
    {
        DebugSettings.Instance.Pause =
            !DebugSettings.Instance.Pause;
    }

    public void ToggleGizmo()
    {
        DebugSettings.Instance.ShowGizmo =
            !DebugSettings.Instance.ShowGizmo;
    }

    public void DeleteAllEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);

        foreach (GameObject enemy in enemies)
        {
            Destroy(enemy);
        }

        Debug.Log($"Deleted {enemies.Length} enemy.");
    }

    public void ResetScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}