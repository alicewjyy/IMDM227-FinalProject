
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class GameOverManager : MonoBehaviour
{
    // UI references
    public GameObject gameOverPanel;
    public GameObject restartButton;

    // gameplay UI to hide
    public GameObject[] gameplayUI;

    // final game over scene
    public string finalGameOverScene = "GameOver";

    // game over sound
    public AudioSource audioSource;
    public AudioClip gameOverSound;

    private bool isGameOver = false;

    public bool IsGameOver => isGameOver;

    private void Awake()
    {
        Time.timeScale = 1f;

        // hide game over panel at the beginning
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    public void ShowGameOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;

        // hide gameplay UI
        foreach (GameObject ui in gameplayUI)
        {
            if (ui != null)
            {
                ui.SetActive(false);
            }
        }

        // display game over panel
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        // play game over sound
        if (audioSource != null &&
            gameOverSound != null)
        {
            audioSource.PlayOneShot(gameOverSound);
        }

        // enable mouse interaction
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // automatically select Restart
        if (EventSystem.current != null &&
            restartButton != null)
        {
            EventSystem.current.SetSelectedGameObject(null);

            EventSystem.current.SetSelectedGameObject(
                restartButton
            );
        }

        // freeze gameplay
        Time.timeScale = 0f;

        Debug.Log("Game Over!");
    }

    public void RestartGame()
    {
        // restore normal time
        Time.timeScale = 1f;

        // reload the original maze
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void QuitGame()
    {
        // check whether ending scene is available
        if (!Application.CanStreamedLevelBeLoaded(
            finalGameOverScene))
        {
            Debug.LogWarning(
                "Final Game Over scene is not available."
            );

            return;
        }

        // restore normal time
        Time.timeScale = 1f;

        // load the final ending scene
        SceneManager.LoadScene(finalGameOverScene);
    }
}
