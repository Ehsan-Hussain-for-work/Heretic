using UnityEngine;
using UnityEngine.Rendering.Universal;

public class PlayerSwordHitbox : MonoBehaviour
{
    public float cooldown = 1.0f;
    public bool isActive;
    public int damage = 20;
    public PlayerController playerController;

    private bool onCooldown = false;
    Collider collider;

    void Start()
    {
        collider = GetComponent<Collider>();
        playerController = GetComponentInParent<PlayerController>();
    }

    private void Update()
    {
        if ((playerController.SwordActive || playerController.animator.GetBool("swordActive")) && !onCooldown)
        {
            isActive = true;
            collider.enabled = true;
        }
        else
        {
            isActive = false;
            collider.enabled = false;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Enemy")){
            return;
        }
        else if (other.CompareTag("Enemy"))
        {
            if(other.GetComponentInParent<AIController>() != null)
            {
                other.GetComponentInParent<AIController>().TakeDamage(damage + Random.Range(2, 10));
                Debug.Log("Skeleton hit! Remaining health: " + other.GetComponentInParent<AIController>().health);
                afterHit();
            }
            else if(other.GetComponentInParent<AIControllerKnight>() != null)
            {
                other.GetComponentInParent<AIControllerKnight>().TakeDamage(damage + Random.Range(2, 10));
                Debug.Log("Knight hit! Remaining health: " + other.GetComponentInParent<AIControllerKnight>().health);
                afterHit();
            }
            else if(other.GetComponentInParent<AIControllerBomber>() != null)
            {
                other.GetComponentInParent<AIControllerBomber>().TakeDamage(damage + Random.Range(2, 10));
                Debug.Log("Bomber hit! Remaining health: " + other.GetComponentInParent<AIControllerBomber>().health);
                afterHit();
            }
            else if(other.GetComponentInParent<AIControllerMegumin>() != null)
            {
                other.GetComponentInParent<AIControllerMegumin>().TakeDamage(damage + Random.Range(2, 10));
                Debug.Log("Megumin hit! Remaining health: " + other.GetComponentInParent<AIControllerMegumin>().health);
                afterHit();
            }
            else if(other.GetComponentInParent<AIControllerKudegra>() != null)
            {
                other.GetComponentInParent<AIControllerKudegra>().TakeDamage(damage + Random.Range(2, 10));
                Debug.Log("Kudegra hit! Remaining health: " + other.GetComponentInParent<AIControllerKudegra>().health);
                afterHit();
            }
            else if(other.GetComponentInParent<AIControllerUltron>() != null)
            {
                other.GetComponentInParent<AIControllerUltron>().TakeDamage(damage + Random.Range(2, 10));
                Debug.Log("Ultron hit! Remaining health: " + other.GetComponentInParent<AIControllerUltron>().health);
                afterHit();
            }
            
        }
    }

    void ResetHitbox()
    {
        onCooldown = false;
    }

    void afterHit()
    {
        onCooldown = true;
            isActive = false;
            collider.enabled = false;
            Invoke(nameof(ResetHitbox), cooldown);
    }
}