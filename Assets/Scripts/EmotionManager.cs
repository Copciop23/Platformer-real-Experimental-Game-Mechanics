using UnityEngine;
using UnityEngine.Events;

public enum EmotionType
{
    Grief,
    Anxiety,
    Hope
}

public class EmotionManager : MonoBehaviour
{
    public static EmotionManager Instance { get; private set; }

    [Header("Scores")]
    public int griefScore;
    public int anxietyScore;
    public int hopeScore;

    [Header("Events")]
    public UnityEvent OnScoresUpdated;
    public UnityEvent<EmotionType> OnDominantEmotionChanged;   // now mainly for ending / env if you want
    public UnityEvent<EmotionType> OnEmotionCollected;         // NEW: fires on each collectible

    private EmotionType currentDominantEmotion;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        UpdateDominantEmotion();

        Instance = this;
        DontDestroyOnLoad(gameObject);   // stays across all scenes
    }

    public void AddEmotion(EmotionType type, int amount)
    {
        switch (type)
        {
            case EmotionType.Grief:
                griefScore += amount;
                break;
            case EmotionType.Anxiety:
                anxietyScore += amount;
                break;
            case EmotionType.Hope:
                hopeScore += amount;
                break;
        }

        OnScoresUpdated?.Invoke();
        OnEmotionCollected?.Invoke(type);   

        UpdateDominantEmotion();        
    }

    void UpdateDominantEmotion()
    {
        EmotionType newDominant = currentDominantEmotion;
        int max = Mathf.Max(griefScore, anxietyScore, hopeScore);

        if (max == griefScore)   newDominant = EmotionType.Grief;
        if (max == anxietyScore) newDominant = EmotionType.Anxiety;
        if (max == hopeScore)    newDominant = EmotionType.Hope;

        if (newDominant != currentDominantEmotion)
        {
            currentDominantEmotion = newDominant;
            OnDominantEmotionChanged?.Invoke(currentDominantEmotion);
        }
    }

    public EmotionType GetDominantEmotion() => currentDominantEmotion;

    public int GetTotalScore() =>
        griefScore + anxietyScore + hopeScore;
}