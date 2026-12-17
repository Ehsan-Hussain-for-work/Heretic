using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class PauseScreen : MonoBehaviour
{

    [SerializeField] private GameObject pauseCanvas;
    [SerializeField] private bool canShortcut = true;
    [SerializeField] private KeyCode pauseKey = KeyCode.Space;
    private bool isPaused = false;
    private KeyValuePair<string, string> prevStat = new KeyValuePair<string, string>();

    void Start()
    {
        pauseCanvas.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(pauseKey) && canShortcut)
        {
            ShowHideNewScreen(pauseCanvas);
        }
    }

    public void ShowHideNewScreen(GameObject pauseCanvas)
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