public class State_Player_Grounded : PlayerState
{
    public State_Player_Grounded(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();

        if (player.TryDash())
        {
            stateMachine.ChangeState(player.dashState);
            return;
        }

        if (player.TryJump() || !player.isGrounded)
        {
            stateMachine.ChangeState(player.inAirState);
            return;
        }

        if (player.inputSet.Player_Normal.BasicAttackAction.WasPerformedThisFrame())
        {
            stateMachine.ChangeState(player.basicAttackState);
            return;
        }
    }

}
