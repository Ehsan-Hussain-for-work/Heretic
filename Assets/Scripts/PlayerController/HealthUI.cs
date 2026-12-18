using UnityEngine;
using TMPro;

public class HealthUI : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private TextMeshProUGUI healthText;

    [Header("Enemy Counter")]
    [SerializeField] private TextMeshProUGUI enemyCountText;
    [SerializeField] private float enemyCountInterval = 0.25f;

    [Header("Swing Cooldown")]
    [SerializeField] private TextMeshProUGUI swingText;
    [SerializeField] private float swingDuration = 1f;

    [Header("Block Cooldown")]
    [SerializeField] private TextMeshProUGUI blockText;
    [SerializeField] private float blockedFlashTime = 0.5f;

    private PlayerController playerController;

    private int lastHealth = int.MinValue;
    private int lastMax = int.MinValue;

    private int lastEnemyCount = -1;
    private float enemyCountTimer;

    private bool wasSwinging;
    private float swingTimer;

    void Update()
    {
        if (playerHealth == null)
            playerHealth = FindAnyObjectByType<PlayerHealth>();

        if (playerController == null && playerHealth != null)
            playerController = playerHealth.GetComponent<PlayerController>();

        if (playerController == null)
            playerController = FindAnyObjectByType<PlayerController>();

        UpdateHealth();
        UpdateEnemyCount();
        UpdateCooldowns();
    }

    private void UpdateHealth()
    {
        if (playerHealth == null) return;

        int current = Mathf.Max(playerHealth.health, 0);
        int max = playerHealth.maxHealth;

        if (current != lastHealth || max != lastMax)
        {
            lastHealth = current;
            lastMax = max;
            UpdateHealthUI(current, max);
        }
    }

    public void UpdateHealthUI(int current, int max)
    {
        if (healthText != null)
            healthText.text = $"Health: {current} / {max}";
    }

    private void UpdateEnemyCount()
    {
        // if (enemyCountText == null) return;

        // enemyCountTimer -= Time.deltaTime;
        // if (enemyCountTimer > 0f && lastEnemyCount >= 0) return;
        // enemyCountTimer = enemyCountInterval;

        // int count = 0;

        // foreach (var e in FindObjectsByType<AIController>())
        //     if (!e.isDead) count++;

        // foreach (var e in FindObjectsByType<AIControllerKnight>())
        //     if (!e.isDead) count++;

        // foreach (var e in FindObjectsByType<AIControllerBomber>())
        //     if (!e.isDead) count++;

        // if (count != lastEnemyCount)
        // {
        //     lastEnemyCount = count;
        //     enemyCountText.text = $"Enemies Alive: {count}";
        // }

        if (ScoreManager.Instance.TotalEnemies() == 0)
        {
            enemyCountText.text = $"Find the unguarded room";
        }
        else
        {
            enemyCountText.text = $"Enemies Alive: {ScoreManager.Instance.TotalEnemies()}";
        }
    }

    private void UpdateCooldowns()
    {
        if (playerController == null || playerController.animator == null) return;

        bool swinging = playerController.animator.GetBool("swordActive");
        bool blocking = playerController.IsBlocking;

        if (swinging && !wasSwinging) swingTimer = swingDuration;

        wasSwinging = swinging;

        swingTimer = swinging ? Mathf.Max(swingTimer - Time.deltaTime, 0f) : 0f;

        DrawCooldown(swingText, swingTimer, swinging || blocking, "Swing");
        DrawBlock();
    }

    private void DrawBlock()
    {
        if (blockText == null) return;

        float remaining = playerController.BlockCooldownRemaining;

        if (playerHealth != null && Time.time - playerHealth.LastBlockedTime < blockedFlashTime)
            blockText.text = "Blocked!";
        else if (remaining > 0f)
            blockText.text = $"Block {remaining:0.0}s";
        else
            blockText.text = "Block ready";
    }

    private void DrawCooldown(TextMeshProUGUI label, float remaining, bool busy, string name)
    {
        if (label != null)
            label.text = remaining > 0f ? $"{name} {remaining:0.0}s" : (busy ? name : $"{name} ready");
    }
}