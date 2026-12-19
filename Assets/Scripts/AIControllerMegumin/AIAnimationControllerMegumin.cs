using UnityEngine; 
using UnityEngine.AI; 
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Animator))]
public class AIAnimationControllerMegumin : MonoBehaviour
{
    public Animator animator { get; private set; }
    public bool isAttacking { get; private set; } = false;
    private AIControllerMegumin aiController;
    private NavMeshAgent agent;


    void Awake()
    {
        animator = GetComponent<Animator>();
        aiController = GetComponent<AIControllerMegumin>();
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        // Update animation parameters 
        UpdateAnimations();
    }

    void UpdateAnimations()
    {
        float speed = agent != null ? agent.velocity.magnitude : 0f;
        animator.SetFloat("CharacterSpeed", speed);
    }

    void AttackStarted() // Attack Animation Event to stop the AI from moving during the attack 
    {
        isAttacking = true;
        aiController.Agent.isStopped = true;
    }
    void AttackEnded() // Attack Animation Event to start the AI after the attack
    {
        isAttacking = false;
        aiController.Agent.isStopped = false;
    }

    void FireballSpawn() // Attack Animation Event to spawn the fireball 
    {
        if (aiController.Player != null)
        {
            Vector3 spawnPosition = transform.position + transform.forward * 1.5f + Vector3.up * 1.5f; //spawn position
            GameObject fireballPrefab = (GameObject) Resources.Load("MeguminFireball"); // Load the fireball prefab from Resources folder
            if (fireballPrefab != null)
            {
                SoundManager.PlaySound(SoundType.Megumin, 0.2f, 1);
                GameObject fireball = Instantiate(fireballPrefab, spawnPosition, Quaternion.identity);
                Rigidbody rb = fireball.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    Vector3 direction = (aiController.Player.position - spawnPosition).normalized;
                    rb.linearVelocity = direction * 10f; 
                }
            }
        }
    }

}
