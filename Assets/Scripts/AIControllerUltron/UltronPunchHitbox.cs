using UnityEngine;

public class UltronPunchHitbox : MonoBehaviour
{
    public int damage = 25;
    public Transform hitPoint;        
    public float hitRadius = 0.5f;
    public LayerMask playerLayer;     

    private bool isActive;
    private bool alreadyHit;

    void ActivateHitboxCannon()   { alreadyHit = false; isActive = true; }
    void DeactivateHitboxCannon() { isActive = false; }

    void FixedUpdate()
    {
        if (!isActive || alreadyHit) return;

        Collider[] hits = Physics.OverlapSphere(hitPoint.position, hitRadius, playerLayer);
        foreach (Collider other in hits)
        {
            PlayerHealth hp = other.GetComponentInParent<PlayerHealth>();
            if (hp != null)
            {
                alreadyHit = true;
                hp.TakeDamage(damage);
                Debug.Log("hit " + other.name);
                break;
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (hitPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(hitPoint.position, hitRadius);
    }
}
