using UnityEngine;
public class State_Enemy_Move : State_Enemy_Grounded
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

    protected override void GroundedUpdate()
    {
        if (enemy.ShouldTurn(enemy.moveSpeed))
        {
            turnOnNextEnter = true;

            stateMachine.ChangeState(enemy.idleState);
            return;
        }

        enemy.rigidbody2D.linearVelocity = new Vector2(enemy.facingDirection * enemy.moveSpeed, enemy.rigidbody2D.linearVelocity.y);
        //enemy.rigidbody2D.linearVelocityX = enemy.facingDirection * enemy.moveSpeed; 이거도 가능 6.6부터
    }
}
