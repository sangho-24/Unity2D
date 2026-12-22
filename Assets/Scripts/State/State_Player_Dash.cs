using UnityEngine;

public class State_Player_Dash : EntityState
{
    private float dashCounter;
    private float originalGravityScale;
    private float dashDirection;

    public State_Player_Dash(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        dashCounter = player.dashDuration;
        dashDirection = player.facingDirection;

        originalGravityScale = player.rigidbody2D.gravityScale;
        player.rigidbody2D.gravityScale = 0f;

        player.rigidbody2D.linearVelocity = new Vector2(dashDirection * player.dashSpeed, 0f);
    }
    public override void Update()
    {
        base.Update();

        dashCounter = Mathf.Max(0f, dashCounter - Time.deltaTime);

        if (dashCounter > 0f)
        {
            return;
        }

        if (!player.isGrounded)
        {
            stateMachine.ChangeState(player.inAirState);
            return;
        }

        stateMachine.ChangeState(player.hasMoveInput ? player.moveState : player.idleState);
    }

    public override void Exit()
    {
        base.Exit();

        player.rigidbody2D.gravityScale = originalGravityScale;
        player.rigidbody2D.linearVelocity = Vector2.zero; // 초기화 필요한지 확인 필요

        player.MoveHorizontal();
    }
}
