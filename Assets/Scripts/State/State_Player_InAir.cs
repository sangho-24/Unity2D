public class State_Player_InAir : PlayerState
{
    public State_Player_InAir(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }
    public override void Enter()
    {
        base.Enter();
    }
    public override void Update()
    {
        base.Update();

        if (player.TryDash())
        {
            stateMachine.ChangeState(player.dashState);
            return;
        }

        player.MoveHorizontal();

        // 코요테 타임 때문에 필요한 점프코드
        if (player.TryJump())
        {
            return;
        }

        if (player.isGrounded)
        {
            stateMachine.ChangeState(player.hasMoveInput ? player.moveState : player.idleState);
            return;
        }
        // 공중 공격
        if (player.TryAirAttack())
        {
            stateMachine.ChangeState(player.airAttackState);
            return;
        }
        // 벽 슬라이드
        if (player.rigidbody2D.linearVelocity.y < 0f && player.IsPressingIntoWall())
        {
            stateMachine.ChangeState(player.wallSlideState);
            return;
        }
    }
}
