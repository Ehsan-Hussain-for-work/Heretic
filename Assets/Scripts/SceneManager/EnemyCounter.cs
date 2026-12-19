using UnityEngine;

public class EnemyCounter : MonoBehaviour
{
    private bool died = false;

    void Awake()
    {
        ScoreManager.Instance.AddEnemy();
    }

    public void OnDestroy()
    {
        if (died)
        {
            return;
        }

        died = true;

        ScoreManager.Instance.LoseEnemy();
    }
}