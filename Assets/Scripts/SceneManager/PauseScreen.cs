using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseScreen : MonoBehaviour
{
    [SerializeField] private GameObject pauseCanvas;

    private KeyCode pauseKey = KeyCode.Space;
    bool isPaused = false;

    void Start()
    {
        pauseCanvas.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(pauseKey))
        {
            ShowHidePauseScreen();
        }
    }

    public void ShowHidePauseScreen()
    {
        isPaused = !pauseCanvas.activeSelf;
        pauseCanvas.SetActive(isPaused);
        Time.timeScale = (isPaused) ? 0f : 1f;
        Cursor.lockState = (isPaused) ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isPaused;
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("StartMenuScene");
    }
}