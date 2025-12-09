using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class EmotionalCollectible : MonoBehaviour
{
    public EmotionType emotionType;
    public int value = 1;
    public AudioClip collectSound;
    public GameObject collectVfx;

    private bool collected = false;

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;
        if (!other.CompareTag("Player")) return;

        collected = true;

        if (EmotionManager.Instance != null)
        {
            EmotionManager.Instance.AddEmotion(emotionType, value);
        }

        if (collectSound != null)
        {
            AudioSource.PlayClipAtPoint(collectSound, transform.position);
        }

        if (collectVfx != null)
        {
            Instantiate(collectVfx, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}