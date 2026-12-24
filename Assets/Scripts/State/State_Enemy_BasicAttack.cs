using UnityEngine;

public class State_Enemy_BasicAttack : EnemyState, IAttackState
{
    private bool isAttackFinished;
    public State_Enemy_BasicAttack(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();

        if (!isAttackFinished)
        {
            return;
        }

        stateMachine.ChangeState(enemy.idleState);
    }

    public void AttackEnd()
    {
        isAttackFinished = true;
    }

    public void AttackHit()
    {
        Debug.Log(enemy.name + "공격 히트!");
    }
}
