using UnityEngine; 
using UnityEngine.AI; 
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Animator))]
public class AIAnimationController : MonoBehaviour
{
    public Animator animator { get; private set; }
    public bool isAttacking { get; private set; } = false;
    private AIController aiController;
    private NavMeshAgent agent;


    void Awake()
    {
        animator = GetComponent<Animator>();
        aiController = GetComponent<AIController>();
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

    void HitPlayerUppercut() // Attack Animation Event to check if the player his hit 
    {
        GameObject objectHit;
        if (aiController.CheckHandsCollision(out objectHit, "Player"))
        {
            PlayerHealth playerHealth = objectHit.GetComponentInParent<PlayerHealth>();
            if (playerHealth != null) { playerHealth.TakeDamage(aiController.damage, transform); }
        }
    }

    void HitPlayerKick() // Attack Animation Event to check if the player his hit 
    {
        GameObject objectHit;
        if (aiController.CheckLegCollision(out objectHit, "Player"))
        {
            PlayerHealth playerHealth = objectHit.GetComponentInParent<PlayerHealth>();
            if (playerHealth != null) { playerHealth.TakeDamage(aiController.damage + 5, transform); }
        }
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

}
