using UnityEngine;
using System.Collections;
using TMPro;

public class EmotionUI : MonoBehaviour
{
    [Header("Emotion UI")]
    public TMP_Text emotionScoresText;
    public TMP_Text emotionMessageText;
    public float messageDisplayTime = 3f;

    [Header("Player UI")]
    public TMP_Text playerHpText;

    private Coroutine messageRoutine;
    private PlayerHealth playerHealth;

    void OnEnable()
    {
        TrySubscribe();
    }

    void OnDisable()
    {
        if (EmotionManager.Instance != null)
        {
            EmotionManager.Instance.OnScoresUpdated.RemoveListener(UpdateScores);
            EmotionManager.Instance.OnEmotionCollected.RemoveListener(OnEmotionCollected);   // <-- changed
        }

        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged.RemoveListener(UpdateHealth);
        }
    }

    void Start()
    {
        if (emotionMessageText != null)
            emotionMessageText.text = "";

        FindPlayerHealth();
        UpdateScores();
        UpdateHealth();
    }

    void TrySubscribe()
    {
        // EmotionManager events
        if (EmotionManager.Instance != null)
        {
            EmotionManager.Instance.OnScoresUpdated.AddListener(UpdateScores);
            EmotionManager.Instance.OnEmotionCollected.AddListener(OnEmotionCollected);
        }

        // PlayerHealth events
        FindPlayerHealth();
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged.AddListener(UpdateHealth);
        }
    }

    void FindPlayerHealth()
    {
        if (playerHealth != null) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
        }
    }

    void UpdateScores()
    {
        if (emotionScoresText == null || EmotionManager.Instance == null) return;

        var em = EmotionManager.Instance;
        emotionScoresText.text =
            $"Grief: {em.griefScore}   Anxiety: {em.anxietyScore}   Hope: {em.hopeScore}";
    }

    void UpdateHealth()
    {
        if (playerHpText == null || playerHealth == null) return;

        playerHpText.text = $"HP: {playerHealth.CurrentHealth}/{playerHealth.maxHealth}";
    }

    // NEW: message from collectibles
    void OnEmotionCollected(EmotionType type)
    {
        if (emotionMessageText == null) return;

        string msg = type switch
        {
            EmotionType.Grief   => "You picked up a painful memory.",
            EmotionType.Anxiety => "You picked up a worrying thought.",
            EmotionType.Hope    => "You picked up a fragment of hope.",
            _                   => ""
        };

        if (messageRoutine != null)
            StopCoroutine(messageRoutine);

        messageRoutine = StartCoroutine(ShowMessageRoutine(msg));
    }

    IEnumerator ShowMessageRoutine(string msg)
    {
        emotionMessageText.text = msg;
        yield return new WaitForSeconds(messageDisplayTime);
        emotionMessageText.text = "";
    }
}