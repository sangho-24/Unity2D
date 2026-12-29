using UnityEngine;

public class State_Enemy_Chase : EnemyState
{
    public State_Enemy_Chase(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();

        if (!enemy.HasTarget())
        {
            stateMachine.ChangeState(enemy.moveState);
            return;
        }

        // 공중에서는 추적 못함
        if (!enemy.isGrounded)
        {
            enemy.rigidbody2D.linearVelocityX = 0f;
            return;
        }

        // 타겟과 X좌표가 거의 같은 경우 정지
        float distanceX = enemy.target.transform.position.x - enemy.transform.position.x;
        if (Mathf.Abs(distanceX) < 0.05f)
        {
            enemy.rigidbody2D.linearVelocityX = 0f;
            return;
        }

        // 추적 방향 결정
        int direction = distanceX > 0f ? 1 : -1;

        if (enemy.facingDirection != direction)
        {
            enemy.Flip();
        }

        if (enemy.TryStartAttack())
        {
            return;
        }

        if (enemy.ShouldTurn(enemy.chaseSpeed))
        {
            enemy.rigidbody2D.linearVelocityX = 0f;
            return;
        }
        enemy.rigidbody2D.linearVelocityX = direction * enemy.chaseSpeed;
    }

    public override void Exit()
    {
        base.Exit();
        enemy.rigidbody2D.linearVelocityX = 0f;
    }
}