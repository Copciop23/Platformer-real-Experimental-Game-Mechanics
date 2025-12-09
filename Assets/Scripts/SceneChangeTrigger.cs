using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class SceneChangeTrigger : MonoBehaviour
{
    [Tooltip("Name of the scene to load (must be in Build Settings).")]
    public string sceneToLoad;

    [Tooltip("Optional delay before loading, to allow animations/fade.")]
    public float loadDelay = 0f;

    void Reset()
    {

        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (string.IsNullOrEmpty(sceneToLoad))
        {
            Debug.LogWarning("SceneChangeTrigger: sceneToLoad is not set.");
            return;
        }


        PlayerHealth ph = other.GetComponent<PlayerHealth>();
        if (ph != null)
        {
            ph.RestoreFullHealth();
        }

        if (loadDelay > 0f)
        {
            StartCoroutine(LoadSceneAfterDelay());
        }
        else
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }

    System.Collections.IEnumerator LoadSceneAfterDelay()
    {
        yield return new WaitForSeconds(loadDelay);
        SceneManager.LoadScene(sceneToLoad);
    }
}