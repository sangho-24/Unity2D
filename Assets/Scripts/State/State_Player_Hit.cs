using UnityEngine;

public class State_Player_Hit : PlayerState
{
    private float hitCounter;
    private int knockbackDirection;

    public State_Player_Hit(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        hitCounter = player.hitDuration;
        Vector2 knockback = player.hitKnockback;

        player.rigidbody2D.linearVelocity = new Vector2(
            knockback.x * knockbackDirection, knockback.y);
    }

    public override void Update()
    {
        base.Update();

        hitCounter -= Time.deltaTime;

        if (hitCounter > 0f)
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
        player.rigidbody2D.linearVelocityX = 0f;
    }

    public void SetKnockbackDirection(int direction)
    {
        knockbackDirection = direction;
    }

}
