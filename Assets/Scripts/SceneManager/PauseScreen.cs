using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class PauseScreen : MonoBehaviour
{

    [SerializeField] private GameObject popupCanvas;
    [SerializeField] private bool canShortcut = true;
    [SerializeField] private KeyCode pauseKey = KeyCode.Space;
    private bool isPaused = false;

    void Start()
    {
        popupCanvas.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(pauseKey) && canShortcut)
        {
            GameplayPopUp(popupCanvas);
        }
    }

    public void GameplayPopUp(GameObject pauseCanvas)
    {
        isPaused = !pauseCanvas.activeSelf;
        pauseCanvas.SetActive(isPaused);
        Time.timeScale = (isPaused) ? 0f : 1f;
        Cursor.lockState = (isPaused) ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isPaused;
    }

    public void MenuPopUp(GameObject pauseCanvas)
    {
        isPaused = !pauseCanvas.activeSelf;
        pauseCanvas.SetActive(isPaused);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("StartMenuScene");
    }
}