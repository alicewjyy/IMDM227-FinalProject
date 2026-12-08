
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class MenuManager : MonoBehaviour
{
    // scene names
    public string gameplayScene = "EnemyEncounter Test";
    public string selectionScene = "Selection";

    // default selected button
    public GameObject defaultButton;

    private void Start()
    {
        // ensure normal time scale
        Time.timeScale = 1f;

        // enable mouse interaction
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // automatically select default button
        if (EventSystem.current != null &&
            defaultButton != null)
        {
            EventSystem.current.SetSelectedGameObject(null);

            EventSystem.current.SetSelectedGameObject(
                defaultButton
            );
        }
    }

    public void StartGame()
    {
        // load the playable maze
        Time.timeScale = 1f;

        SceneManager.LoadScene(gameplayScene);
    }

    public void ReturnToSelection()
    {
        // return to main menu
        Time.timeScale = 1f;

        SceneManager.LoadScene(selectionScene);
    }
}
