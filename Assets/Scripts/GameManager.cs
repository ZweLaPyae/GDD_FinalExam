using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject pauseMenuUI;
    
    [Header("Scene Names")]
    public string mainMenuScene = "MainMenu";
    
    private bool isPaused = false;
    
    void Start()
    {
        // Make sure pause menu is hidden at start
        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(false);
        }
    }
    
    void Update()
    {
        // Check for Escape key press
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }
    
    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f; // Pause the game
        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(true);
        }
        Cursor.lockState = CursorLockMode.None; // Show cursor
    }
    
    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f; // Resume the game
        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(false);
        }
        Cursor.lockState = CursorLockMode.Locked; // Hide cursor (for games that need it)
    }
    
    public void RestartGame()
    {
        Time.timeScale = 1f; // Make sure time is normal before reloading
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    public void BackToMainMenu()
    {
        Time.timeScale = 1f; // Make sure time is normal before changing scenes
        SceneManager.LoadScene(mainMenuScene);
    }
}