using UnityEngine;
using UnityEngine.Events;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 3;

    [Header("Emotion Reward")]
    public EmotionType emotionRewardType = EmotionType.Grief;
    public int emotionRewardAmount = 1;

    public UnityEvent OnDeath;

    private int currentHealth;
    private bool isDead = false;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;


        if (EmotionManager.Instance != null && emotionRewardAmount != 0)
        {
            EmotionManager.Instance.AddEmotion(emotionRewardType, emotionRewardAmount);
        }

     
        Destroy(gameObject);

        OnDeath?.Invoke();
    }


    public void DestroySelf()
    {
        Destroy(gameObject);
    }
}