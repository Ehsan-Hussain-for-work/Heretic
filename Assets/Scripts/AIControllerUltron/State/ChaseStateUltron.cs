public class ChaseStateUltron : IState
{
    private AIControllerUltron aiController;

    public StateType Type => StateType.Chase;

    public ChaseStateUltron(AIControllerUltron aiController)
    {
        this.aiController = aiController;
    }

    public void Enter()
    {
        // No animations, so no need to set any animator parameters 
    }

    public void Execute()
    {
        if (aiController.health <= 0)
        {
            aiController.Die();
        }

        if (aiController.aiAnimationController.isAttacking)
        {
            aiController.Agent.isStopped = true;
            return;
        }

        if (aiController.PlayerInAttackRange() && aiController.AbilityCooldownElapsed())
        {
            aiController.StateMachine.TransitionToState(StateType.Attack);
            return;
        }

        aiController.Agent.isStopped = false;
        aiController.Agent.destination = aiController.Player.position;
    }

    public void Exit()
    {
        // No cleanup necessary 
    }
}
