using UnityEngine;

public class MeguminFireballHitbox : MonoBehaviour
{
    public int damage = 20;
    Collider collider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
