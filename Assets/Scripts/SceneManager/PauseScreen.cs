using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseScreen : MonoBehaviour
{
    private Canvas canvas;
    private KeyCode pauseKey = KeyCode.Space;
    void Start()
    {
        canvas = GameObject.FindWithTag("PauseScreen").GetComponent<Canvas>();
    }

    void Update()
    {
        if (Input.GetKeyDown(pauseKey))
        {
            ShowHidePauseScreen();
        }
    }

    private void ShowHidePauseScreen()
    {
        //canvasGroup.alpha = 1f;
        //canvasGroup.interactable = true;
        //canvasGroup.blocksRaycasts = true;

        canvas.SetActive(!canvas.activeSelf);
        Time.timeScale = (Time.timeScale == 0f) ? 1f : 0f;
        Cursor.lockState = (Cursor.lockState == CursorLockMode.Locked) ? CursorLockMode.None : CursorLockMode.None;
        Cursor.visible = !Cursor.visible;
    }

    private void Hide()
    {
        //canvasGroup.alpha = 0f;
        //canvasGroup.interactable = false;
        //canvasGroup.blocksRaycasts = false;
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("StartMenu");
    }
}
