using UnityEngine;

public class EnemyCounter : MonoBehaviour
{
    private bool died = false;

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