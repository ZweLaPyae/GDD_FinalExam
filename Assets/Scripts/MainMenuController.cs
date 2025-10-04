using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Game Scene Names")]
    public string drivingGameScene = "Prototype 1";
    public string flyingGameScene = "Challenge 1";
    public string sumoGameScene = "Prototype 4";

    // Called when Mad Driver button is pressed
    public void PlayDrivingGame()
    {
        Debug.Log("Loading Driving Game: " + drivingGameScene);
        SceneManager.LoadScene(drivingGameScene);
    }

    // Called when Fly Like a Bird button is pressed
    public void PlayFlyingGame()
    {
        Debug.Log("Loading Flying Game: " + flyingGameScene);
        SceneManager.LoadScene(flyingGameScene);
    }

    // Called when I'm a Sumo and a Ball button is pressed
    public void PlaySumoGame()
    {
        Debug.Log("Loading Sumo Game: " + sumoGameScene);
        SceneManager.LoadScene(sumoGameScene);
    }

    // Called when Exit button is pressed
    public void ExitGame()
    {
        Debug.Log("Exiting Game...");
        
        #if UNITY_EDITOR
            // Stop playing in Unity Editor
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            // Quit the application in built game
            Application.Quit();
        #endif
    }
}