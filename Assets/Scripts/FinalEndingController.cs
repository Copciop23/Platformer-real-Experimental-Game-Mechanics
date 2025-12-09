using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class FinalEndingController : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text endingText;

    [Header("Return to Main Menu")]
    [Tooltip("Name of the main menu scene (must be in Build Settings).")]
    public string mainMenuSceneName = "MainMenu";
    [Tooltip("Seconds to wait before returning to the main menu.")]
    public float returnDelay = 10f;

    void Start()
    {
        if (endingText == null)
        {
            Debug.LogWarning("FinalEndingController: endingText is not assigned.");
            return;
        }

        if (EmotionManager.Instance == null)
        {
            endingText.text = "Your journey ends in uncertainty.\n(No emotion data found.)";
        }
        else
        {
            EmotionType dom = EmotionManager.Instance.GetDominantEmotion();

            switch (dom)
            {
                case EmotionType.Grief:
                    endingText.text =
                        "ENDING: GRIEF\n\n" +
                        "You remain among the ruins of your memories.\n" +
                        "The world stays muted, but at least you know their shape.";
                    break;

                case EmotionType.Anxiety:
                    endingText.text =
                        "ENDING: ANXIETY\n\n" +
                        "The storm never fully calms.\n" +
                        "You keep moving, always bracing for the next tremor in your heart.";
                    break;

                case EmotionType.Hope:
                    endingText.text =
                        "ENDING: HOPE\n\n" +
                        "Color quietly returns.\n" +
                        "The past still hurts, but you step forward under a softer sky.";
                    break;

                default:
                    endingText.text =
                        "ENDING: MIXED\n\n" +
                        "You reach the end carrying many feelings.\n" +
                        "No single emotion defines your journey.";
                    break;
            }
        }

        if (!string.IsNullOrEmpty(mainMenuSceneName))
        {
            StartCoroutine(ReturnToMainMenuAfterDelay());
        }
        else
        {
            Debug.LogWarning("FinalEndingController: mainMenuSceneName is empty, not returning.");
        }
    }

    IEnumerator ReturnToMainMenuAfterDelay()
    {
        yield return new WaitForSeconds(returnDelay);
        SceneManager.LoadScene(mainMenuSceneName);
    }
}