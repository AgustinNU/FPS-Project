using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuControllerScript : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Playground";
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject recordsPanel;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void PlayGame()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SceneManager.LoadScene(gameSceneName);
    }
    public void Records()
    {
        if (recordsPanel != null)
            recordsPanel.SetActive(!recordsPanel.activeSelf);
    }

    public void Options()
    {
        if (optionsPanel != null)
            optionsPanel.SetActive(!optionsPanel.activeSelf);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
