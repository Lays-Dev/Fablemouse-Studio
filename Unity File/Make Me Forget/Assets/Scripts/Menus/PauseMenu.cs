using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

// put this on the pause canvas, NOT on the panel
public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    public string mainMenuScene = "MainMenu";

    // drag in stuff that uses E (PlayerMovement, BranchPickup, TreeSequence, MiniGameParts)
    public Behaviour[] scriptsToDisable;

    private bool isPaused = false;
    private readonly List<Behaviour> turnedOff = new List<Behaviour>();   // only the ones WE turned off

    private void Start() { pausePanel.SetActive(false); }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused) Resume();
            else Pause();
        }
    }

    // freeze!!
    public void Pause()
    {
        if (isPaused) return;
        isPaused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f;

        // no sneaky E presses while paused. skip ones already off (minigame/cutscene) so resume doesnt turn them back on
        turnedOff.Clear();
        foreach (var script in scriptsToDisable)
            if (script != null && script.enabled) { script.enabled = false; turnedOff.Add(script); }
    }

    public void Resume()
    {
        if (!isPaused) return;
        isPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;

        foreach (var script in turnedOff)
            if (script != null) script.enabled = true;
        turnedOff.Clear();
    }
    public void SaveGame()
    {
        if (GameSaveManager.Instance != null) { GameSaveManager.Instance.SaveGame(); Debug.Log("Game saved successfully!"); }
        else Debug.LogWarning("GameSaveManager not found!");
    }

    // bye back to the menu (unfreeze first or the menu's frozen too lol)
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }

    // rage quit 
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}