using UnityEngine;

public class UltronLaser : MonoBehaviour
{
    public int damage = 20;
    Collider collider;
    
    void Start()
    {
        collider = GetComponent<Collider>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
            if (playerHealth != null) { 
                playerHealth.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
    }
}
