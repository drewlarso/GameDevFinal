using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Combatant : MonoBehaviour
{
    public Animator animator;
    public TurnController turnController;
    public CanvasGroup gameOverScreen;
    public CanvasGroup winScreen;

    public int maxHealth = 300;
    public string displayName = "combatant";
    public bool isPlayer = false;
    public bool isDead = false;
    public int health = 100;
    public bool showHealthBar = false;

    public UnityEvent<Combatant> OnDied;

    private static int enemiesAlive = 3; // DONT DO THIS

    private void Start()
    {
        health = maxHealth;
        gameOverScreen?.gameObject.SetActive(false);
        winScreen?.gameObject.SetActive(false);
    }

    public void TakeDamage(int amount)
    {
        health = Math.Clamp(health - amount, 0, maxHealth);

        Debug.Log($"{health}/{maxHealth}");

        if (health == 0)
            StartCoroutine(Died());
    }

    private IEnumerator Died()
    {
        OnDied.Invoke(this);
        animator.SetTrigger("Die");
        isDead = true;
        if (isPlayer)
        {
            yield return new WaitForSeconds(3);
            gameOverScreen.gameObject.SetActive(true);
            float timer = 0f;
            while (timer < 1f)
            {
                gameOverScreen.alpha = Mathf.Lerp(0f, 1f, timer);
                timer += Time.deltaTime;
                yield return null;
            }
            gameOverScreen.alpha = 1f;
        }
        else
        {
            enemiesAlive--;
            if (enemiesAlive == 0)
            {
                yield return new WaitForSeconds(3);
                winScreen.gameObject.SetActive(true);
                float timer = 0f;
                while (timer < 1f)
                {
                    winScreen.alpha = Mathf.Lerp(0f, 1f, timer);
                    timer += Time.deltaTime;
                    yield return null;
                }
                winScreen.alpha = 1f;
                yield return new WaitForSeconds(5);
            }
        }
    }
}
