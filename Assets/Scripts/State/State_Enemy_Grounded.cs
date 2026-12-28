using UnityEngine;

public abstract class State_Enemy_Grounded : EnemyState
{
    public State_Enemy_Grounded(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    public sealed override void Update()
    {
        base.Update();

        if (!enemy.isGrounded)
        {
            enemy.rigidbody2D.linearVelocityX = 0f;
            return;
        }

        if (enemy.TryDetectTarget())
        {
            stateMachine.ChangeState(enemy.chaseState);
            return;
        }

        GroundedUpdate();
    }

    protected abstract void GroundedUpdate();

}
