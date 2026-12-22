using UnityEngine;

public class State_Player_BasicAttack : PlayerState, IAttackState
{
    private int MaxCombo => player.basicAttacks.Length;

    private int comboIndex;
    private bool comboQueued;
    private bool isAttackFinished;

    public State_Player_BasicAttack(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        player.HandleFlip();

        comboIndex = 1;
        StartAttack();

        player.rigidbody2D.linearVelocity = new Vector2(0f, player.rigidbody2D.linearVelocity.y);
    }

    public override void Update()
    {
        base.Update();
        if (player.TryDash())
        {
            stateMachine.ChangeState(player.dashState);
            return;
        }
        player.MoveHorizontal(0.5f, false);
        // 다음 공격 입력 예약
        if (comboIndex < MaxCombo && player.inputSet.Player_Normal.BasicAttackAction.WasPerformedThisFrame())
        {
            comboQueued = true;
        }

        if (!isAttackFinished)
        {
            return;
        }

        if (!player.isGrounded)
        {
            stateMachine.ChangeState(player.inAirState);
            return;
        }

        if (comboQueued)
        {
            comboIndex++;
            StartAttack();
            return;
        }
        stateMachine.ChangeState(player.hasMoveInput ? player.moveState : player.idleState);
    }

    private void StartAttack()
    {
        comboQueued = false;
        isAttackFinished = false;

        player.animator.SetInteger("ComboIndex", comboIndex);
    }

    public void AttackHit()
    {
        int index = comboIndex - 1;

        if (index < 0 || index >= player.basicAttacks.Length)
        {
            Debug.LogWarning($"잘못된 공격 인덱스: {index}");
            return;
        }

        player.ApplyAttack(player.basicAttacks[index]);
    }

    public void AttackEnd()
    {
        isAttackFinished = true;
    }

    public override void Exit()
    {
        base.Exit();
        player.animator.SetInteger("ComboIndex", 0);
    }
}
