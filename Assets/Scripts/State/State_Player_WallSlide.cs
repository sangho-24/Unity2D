public class State_Player_WallSlide : PlayerState
{
    public State_Player_WallSlide(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.ApplyWallSlide();
    }

    public override void Update()
    {
        base.Update();

        if (player.TryJump())
        {
            stateMachine.ChangeState(player.inAirState);
            return;
        }

        if (player.isGrounded)
        {
            stateMachine.ChangeState(player.hasMoveInput ? player.moveState : player.idleState);
            return;
        }

        if (!player.IsPressingIntoWall())
        {
            if (!player.hasMoveInput)
            {
                player.Flip(); // 스프라이트가 뒤집는게 자연스러울 경우 (벽보는 스프라이트면 없어도 됨)
            }
            player.MoveHorizontal(); // 반대 방향을 눌렀다면 즉시 벽에서 떨어진다. (레이가 반대로)
            stateMachine.ChangeState(player.inAirState);
            return;
        }

        player.ApplyWallSlide();
    }
}
