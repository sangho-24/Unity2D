using UnityEngine;

public class State_Slime_ChargeAttack : EnemyState, IAttackState
{
    private enum Phase { Ready, Dash, Recovery }

    private readonly Enemy_Slime slime;
    private Phase phase;
    private int direction;
    private float deadline;
    public override bool HasSuperArmor => phase == Phase.Ready || phase == Phase.Dash;

    public State_Slime_ChargeAttack(Enemy_Slime slime, StateMachine stateMachine, string animBoolName) : base(slime, stateMachine, animBoolName)
    {
        this.slime = slime;
    }

    public override void Enter()
    {
        base.Enter();
        phase = Phase.Ready;
        direction = slime.facingDirection;
        slime.rigidbody2D.linearVelocityX = 0f;
        // 데드라인 지우는것도 좋을듯. (공속 느려지는거 대비)
        deadline = Time.time + 1.6f;
    }

    public override void Update()
    {
        base.Update();
        TickMovement();

        if (Time.time < deadline)
        {
            return;
        }

        if (phase != Phase.Recovery)
        {
            BeginRecovery();
            return;
        }

        stateMachine.ChangeState(slime.HasTarget() ? slime.chaseState : slime.moveState);
    }

    private void TickMovement()
    {
        if (phase != Phase.Dash)
        {
            return;
        }

        if (slime.IsChargeBlocked(direction) || Time.time >= deadline)
        {
            BeginRecovery();
            return;
        }

        slime.rigidbody2D.linearVelocity = new Vector2(direction * slime.chargeSpeed, slime.rigidbody2D.linearVelocity.y);
    }
    private void BeginRecovery()
    {
        if (phase == Phase.Recovery)
        {
            return;
        }

        phase = Phase.Recovery;
        slime.rigidbody2D.linearVelocityX = 0f;
        deadline = Time.time + slime.recoveryTime;
    }

    public void AttackHit()
    {
        if (phase != Phase.Ready)
        {
            return;
        }

        phase = Phase.Dash;
        deadline = Time.time + 0.5f;
    }
    public void AttackEnd()
    {
        BeginRecovery();
    }
    public override void Exit()
    {
        base.Exit();
        slime.rigidbody2D.linearVelocityX = 0f;
    }
}
