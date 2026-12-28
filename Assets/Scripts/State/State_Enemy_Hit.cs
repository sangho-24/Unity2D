using UnityEngine;

public class State_Enemy_Hit : EnemyState
{
    private float hitCounter;
    private int knockbackDirection;

    public State_Enemy_Hit(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        ApplyHit();
    }
    public override void Exit()
    {
        base.Exit();
        enemy.rigidbody2D.linearVelocityX = 0f;
    }
    public override void Update()
    {
        base.Update();
        hitCounter -= Time.deltaTime;
        if (hitCounter > 0f)
        {
            return;
        }
        stateMachine.ChangeState(enemy.HasTarget() ? enemy.chaseState : enemy.moveState);
    }
    private void ApplyHit()
    {
        hitCounter = enemy.hitDuration;
        Vector2 knockback = enemy.hitKnockback;
        enemy.rigidbody2D.linearVelocity = new Vector2(
            knockback.x * knockbackDirection, knockback.y);
    }
    public void RefreshHit()
    {
        ApplyHit();
        enemy.animator.Play(0, 0, 0f);
    }

    public void SetKnockbackDirection(int direction)
    {
        knockbackDirection = direction;
    }
}
