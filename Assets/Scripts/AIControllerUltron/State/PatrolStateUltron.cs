using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class PatrolStateUltron : IState
{
    private AIControllerUltron aiController;
    private int currentWaypointIndex = 0;
    private bool isWaiting = false;

    public StateType Type => StateType.Patrol;

    public PatrolStateUltron(AIControllerUltron aiController)
    {
        this.aiController = aiController;
    }

    public void Enter()
    {
        aiController.Agent.isStopped = false;
    }

    public void Execute()
    {
        if (aiController.health <= 0)
        {
            aiController.Die();
        }

        if (aiController.CanSeePlayer())
        {
            aiController.StateMachine.TransitionToState(StateType.Chase);
            return;
        }

    }

    public void Exit()
    {
        aiController.Agent.isStopped = false;
    }
}