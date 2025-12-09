using UnityEngine;
using UnityEngine.SceneManagement;

public class UIButtonChangeScene : MonoBehaviour
{
    [Tooltip("Name of the scene to load (must be in Build Settings).")]
    public string sceneToLoad;

    public void ChangeScene()
    {
        if (string.IsNullOrEmpty(sceneToLoad))
        {
            Debug.LogWarning("UIButtonChangeScene: sceneToLoad is not set.");
            return;
        }

        SceneManager.LoadScene(sceneToLoad);
    }

    public void QuitGame()
    {

        Debug.Log("Quit Game");
        Application.Quit();
    }
}