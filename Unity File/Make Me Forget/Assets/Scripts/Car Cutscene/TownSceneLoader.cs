using UnityEngine;
using UnityEngine.SceneManagement;
// Using Scene Management because this script will load the town scene.

// To set up this script, attach it to Scene Loader Manager GameObject. 
// Go to Dialogue System GameObject.
// On Dialogue Complete () drag in Scene Loader Manager GameObject.
// TownSceneLoader.LoadNextScene()

public class TownSceneLoader : MonoBehaviour
{
    [Header("Debug Log")]
    [SerializeField] private bool showDebugLogs = true;

    [Header("Scene Settings")]
    [Tooltip("Exact name of Town Scene.")]
    public string sceneToLoad = "Town";

    public void LoadNextScene()
    {
        if (showDebugLogs)
        {
            Debug.Log("Dialogue finished, loading " + sceneToLoad);
        }

        SceneManager.LoadScene(sceneToLoad);
    }

}
