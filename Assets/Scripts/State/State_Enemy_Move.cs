using UnityEngine;
public class State_Enemy_Move : EnemyState
{
    private bool turnOnNextEnter = false;
    public State_Enemy_Move(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        if (turnOnNextEnter)
        {
            enemy.Flip();
            turnOnNextEnter = false;
        }
    }

    public override void Update()
    {
        base.Update();

        // 공중에서 이동, 방향전환 금지
        if (!enemy.isGrounded)
        {
            enemy.rigidbody2D.linearVelocityX = 0f;
            return;
        }

        // 벽이나 바닥 감지
        if (enemy.ShouldTurn())
        {
            turnOnNextEnter = true;

            stateMachine.ChangeState(enemy.idleState);
            return;
        }

        enemy.rigidbody2D.linearVelocity = new Vector2(enemy.facingDirection * enemy.moveSpeed, enemy.rigidbody2D.linearVelocity.y);
        //enemy.rigidbody2D.linearVelocityX = enemy.facingDirection * enemy.moveSpeed; 이거도 가능 6.6부터
    }
}
