using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 5;

    public UnityEvent OnDeath;
    public UnityEvent OnHealthChanged;

    private int currentHealth;
    private PlayerMovement2D movement;

    public int CurrentHealth => currentHealth;

    [Header("Death / Reload")]
    public float reloadDelay = 2f;   

    void Awake()
    {
        movement = GetComponent<PlayerMovement2D>();
        RestoreFullHealth();     
    }


    public void RestoreFullHealth()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke();
    }

    public void TakeDamage(int amount)
    {
        if (currentHealth <= 0) return;

        currentHealth -= amount;
        if (currentHealth < 0) currentHealth = 0;

        OnHealthChanged?.Invoke();

        if (currentHealth <= 0)
        {
            Die();
        }
    }


    public void KillNow()
    {
        if (currentHealth <= 0) return;

        currentHealth = 0;
        OnHealthChanged?.Invoke();
        Die();
    }

    void Die()
    {
        if (movement != null)
        {
            movement.Die();
        }

        OnDeath?.Invoke();


        StartCoroutine(ReloadSceneAfterDelay());
    }

    IEnumerator ReloadSceneAfterDelay()
    {
        yield return new WaitForSeconds(reloadDelay);

        var scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.buildIndex);
  
    }
}