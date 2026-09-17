using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Scene Settings")]
    [Tooltip("Name of the gameplay scene to load when Start is pressed.")]
    public string gameSceneName = "The_Viking_Village";

    [Header("Optional Settings")]
    [Tooltip("Enable debug messages for testing in Editor.")]
    public bool enableDebugLogs = true;

    // Called when the Start button is clicked
    public void StartGame()
    {
        if (enableDebugLogs)
            Debug.Log("⚔️ Start button clicked — Loading scene: " + gameSceneName);

        SceneManager.LoadScene(gameSceneName);
    }

    // Called when the Exit button is clicked
    public void ExitGame()
    {
        if (enableDebugLogs)
            Debug.Log("❌ Exit button clicked — Quitting the game...");

#if UNITY_EDITOR
        // Quit play mode in the editor
        UnityEditor.EditorApplication.isPlaying = false;
#else
       // Quit the actual game build

      Application.Quit();
#endif
    }
}
