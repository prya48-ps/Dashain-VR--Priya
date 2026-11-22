using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    // Array of scene names in the order you want them to load
    private string[] sceneNames = { "Scene 2", "Scene 3", "Scene 4", "Scene 5", "Scene 6", "Scene 7" };
    private int currentSceneIndex = 1;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            // Check if there are scenes left to load
            if (currentSceneIndex < sceneNames.Length)
            {
                // Debug log to show which scene is about to load
                Debug.Log("Loading " + sceneNames[currentSceneIndex]);

                // Load the scene by its name
                SceneManager.LoadScene(sceneNames[currentSceneIndex]);

                // Increment the scene index after the scene is loaded
                currentSceneIndex++;
            }
            else
            {
                // If no more scenes to load
                Debug.Log("No more scenes to load.");
            }
        }
    }
}
