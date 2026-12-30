using UnityEngine;

public class State_Enemy_Dead : EnemyState, IDeathState
{
    public State_Enemy_Dead(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        enemy.rigidbody2D.linearVelocity = Vector2.zero;
        enemy.rigidbody2D.simulated = false;

        enemy.fx.enabled = false;
    }

    public void DeathEnd()
    {
        Object.Destroy(enemy.gameObject);
    }
}
