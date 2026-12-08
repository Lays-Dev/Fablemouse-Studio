using UnityEngine;
using UnityEngine.SceneManagement;

// This script is used to play back ground music for the missing poster scene, car cutscene, and town.
// In the future town will have its own music.
public class MusicManagerPersistence : MonoBehaviour
{
    private void Awake()
    {
        // Keep this music manager alive between scenes.
        // Only works if this script is attached to music manager.
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        // Listen for scene changes. 
        // Unitys scene management system will add the scene to the OnSceneLoaded() method when its finished loading
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // Runs when a component becuomes inactive.
    private void OnDisable()
    {
        // Stop notifiying the script about scene changes.
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Scene scene is the scene that just loaded.
    // LoadSceneMode mode tells unity how the scene was loaded. ( Normally or Additively )
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("Loaded Scene: " + scene.name);

        // Destroy original music when these scenes load.
        // In the future, when town has its own music, add || scene.name == "Town".
        if (scene.name == "Forest" || scene.name == "Main Menu")
        {
            Debug.Log("Stopping original music in " + scene.name);

            Destroy(gameObject);
        }
    }
}
