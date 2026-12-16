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

}
