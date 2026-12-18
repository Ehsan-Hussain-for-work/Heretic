using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AttackStateUltron : IState
{
    private AIControllerUltron aiController;
    private float attackCooldown = 6.5f; // seconds between attacks 
    private float lastAttackTime = -999f;
    private bool attackRequested;
    public StateType Type => StateType.Attack;

    public AttackStateUltron(AIControllerUltron aiController)
    {
        this.aiController = aiController;
    }

    public void Enter()
    {
        aiController.Agent.isStopped = true;
        attackRequested = false;
    }

    public void Execute()
    {
        if (aiController.health <= 0){ aiController.Die(); }

        if (aiController.aiAnimationController.isAttacking){ attackRequested = false; return; }

        if (attackRequested) { 
            aiController.StateMachine.TransitionToState(StateType.Chase); 
            return; 
        }
    
        // Limit how often the AI attacks 
        if (Time.time - lastAttackTime > attackCooldown)
        {
            lastAttackTime = Time.time;
            
            if (aiController.closeRangeAttackCollider.bounds.Contains(aiController.Player.position))
                aiController.aiAnimationController.animator.SetTrigger(Random.Range(0, 2) == 0 ? "doPunch" : "doKick");
            else if (aiController.longRangeAttackCollider.bounds.Contains(aiController.Player.position))
                aiController.aiAnimationController.animator.SetTrigger(Random.Range(0, 2) == 0 ? "doBlast" : "doLaser");
            else if (aiController.summonRangeAttackCollider.bounds.Contains(aiController.Player.position))
                aiController.aiAnimationController.animator.SetTrigger("doSummon");
            else
            {
                // If the player is not in any attack range, transition back to Chase state 
                aiController.StateMachine.TransitionToState(StateType.Chase);
                return;
            }
            
            aiController.lastAttackTime = Time.time;
            attackRequested = true;
        }
    }

    public void Exit()
    {
        aiController.Agent.isStopped = false;
    }
}