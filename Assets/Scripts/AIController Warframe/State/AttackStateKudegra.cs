using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AttackStateKudegra : IState
{
    private AIControllerKudegra aiController;
    private float attackCooldown = 7f; // seconds between attacks 
    private float lastAttackTime = -999f;

    public StateType Type => StateType.Attack;

    public AttackStateKudegra(AIControllerKudegra aiController)
    {
        this.aiController = aiController;
    }

    public void Enter()
    {
        aiController.Agent.isStopped = true;
    }

    public void Execute()
    {
        if (aiController.health <= 0)
        {
            aiController.Die();
        }

        // If player moves out of attack range, go back to chase 
        if (Vector3.Distance(aiController.transform.position, aiController.Player.position) > aiController.AttackRange)
        {
            if (aiController.aiAnimationController.isAttacking)
            {
               return; 
            }

            aiController.StateMachine.TransitionToState(StateType.Chase);
            return; 
        }

        // Limit how often the AI attacks 
        if (Time.time - lastAttackTime > attackCooldown)
        {
            lastAttackTime = Time.time;
            
            aiController.aiAnimationController.animator.SetTrigger("doAttack");  
        }
    }

    public void Exit()
    {
        aiController.Agent.isStopped = false;
    }
}