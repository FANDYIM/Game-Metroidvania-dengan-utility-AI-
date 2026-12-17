using UnityEngine;
using Unity.Cinemachine;
using System.Collections;

public class MainMenuController : MonoBehaviour
{
    public GameObject menuPanel;

    public CinemachineCamera menuCamera;
    public CinemachineCamera gameplayCamera;

    public Player player;

    public float transitionTime = 2.5f;

    void Start()
    {
        player.CanMove = false;

        menuCamera.gameObject.SetActive(true);
        gameplayCamera.gameObject.SetActive(false);
    }

    public void PlayGame()
    {
        StartCoroutine(StartGame());
    }

    IEnumerator StartGame()
    {
        menuPanel.SetActive(false);

        gameplayCamera.gameObject.SetActive(true);

        yield return new WaitForSeconds(transitionTime);

        menuCamera.gameObject.SetActive(false);

        player.CanMove = true;
    }

    public void QuitGame()
    {
        Debug.Log("Exiting game...");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void ExitGame()
    {
        QuitGame();
    }
}
