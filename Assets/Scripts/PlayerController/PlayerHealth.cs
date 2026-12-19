using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public static int PreviousSceneBuildIndex { get; private set; }

    public int maxHealth = 100;
    public int health { get; private set; }

    [SerializeField] private float blockAngle = 120f;
    public float LastBlockedTime { get; private set; } = -999f;
    private PlayerController controller;

    // Shadow Dash makes the player immune while it lasts
    private bool IsInvulnerable => controller != null && controller.IsDashing;

    void Start()
    {
        health = maxHealth;
        controller = GetComponent<PlayerController>();
    }

    public void Heal(int amount)
    {
        health = Mathf.Min(health + amount, maxHealth);
    }

    public void TakeDamage(int damage, Transform attacker)
    {
        if (IsInvulnerable) return;

        if (attacker != null && controller != null && controller.IsBlocking)
        {
            Vector3 toAttacker = attacker.position - transform.position;
            toAttacker.y = 0f;

            if (Vector3.Angle(transform.forward, toAttacker) <= blockAngle / 2f)
            {
                damage = Mathf.CeilToInt(damage / 2f);
                LastBlockedTime = Time.time;
            }
        }

        TakeDamage(damage);
    }

    public void TakeDamage(int damage)
    {
        if (IsInvulnerable) return;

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