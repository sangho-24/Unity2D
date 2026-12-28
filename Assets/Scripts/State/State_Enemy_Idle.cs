using UnityEngine;

public class State_Enemy_Idle : State_Enemy_Grounded
{
    private float timer;
    public State_Enemy_Idle(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        enemy.rigidbody2D.linearVelocity = new Vector2(0f, enemy.rigidbody2D.linearVelocity.y);
        timer = enemy.idleDuration;
    }

    protected override void GroundedUpdate()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            stateMachine.ChangeState(enemy.moveState);
        }
    }
}
