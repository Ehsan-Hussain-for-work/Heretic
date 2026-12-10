using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public static int PreviousSceneBuildIndex { get; private set; }

    public int maxHealth = 100;
    public int health { get; private set; }

    void Start()
    {
        health = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        Debug.Log("Player Health: " + health);

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Player died!");
        PreviousSceneBuildIndex = SceneManager.GetActiveScene().buildIndex;
        gameObject.SetActive(false);
        SceneManager.LoadScene("GameOver");
    }
}