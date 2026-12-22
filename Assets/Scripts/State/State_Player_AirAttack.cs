using UnityEngine;

public class State_Player_AirAttack : PlayerState, IAttackState
{
    private int MaxCombo => Mathf.Min(player.jumpAttacks.Length, player.fallAttacks.Length);

    private int comboIndex;
    private bool comboQueued;
    private bool isAttackFinished;
    private bool isFallAttack;

    private float originalGravityScale;
    private const float FallGravityMultiplier = 0.2f;

    public State_Player_AirAttack(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }
    public override void Enter()
    {
        base.Enter();

        comboIndex = 1;
        originalGravityScale = player.rigidbody2D.gravityScale;

        StartAttack();
    }

    public override void Update()
    {
        base.Update();

        if (player.TryDash())
        {
            stateMachine.ChangeState(player.dashState);
            return;
        }

        UpdateAttackGravity();
        player.MoveHorizontal(0.5f, false);

        // 다음 공격 입력 예약
        if (!player.isGrounded && comboIndex < MaxCombo &&
            player.inputSet.Player_Normal.BasicAttackAction.WasPerformedThisFrame())
        {
            comboQueued = true;
        }

        if (!isAttackFinished)
        {
            return;
        }

        // 착지해도 현재 타격을 끝낸 뒤 지상 상태로 전환한다.
        if (player.isGrounded)
        {
            stateMachine.ChangeState(player.hasMoveInput ? player.moveState : player.idleState);
            return;
        }

        // 다음 콤보 실행
        if (comboQueued)
        {
            comboIndex++;
            StartAttack();
            return;
        }

        stateMachine.ChangeState(player.inAirState);
    }

    private void UpdateAttackGravity()
    {
        Rigidbody2D body = player.rigidbody2D;
        bool isFalling = !player.isGrounded && body.linearVelocity.y < 0f;
        float targetGravity = isFalling ? originalGravityScale * FallGravityMultiplier : originalGravityScale;

        if (body.gravityScale != targetGravity)
        {
            body.gravityScale = targetGravity;
        }
    }

    private void StartAttack()
    {
        comboQueued = false;
        isAttackFinished = false;

        // 공격 시작 시점의 상승/하강 여부 저장
        isFallAttack = player.rigidbody2D.linearVelocity.y <= 0f;

        player.animator.SetBool("IsFallAttack", isFallAttack);
        player.animator.SetInteger("ComboIndex", comboIndex);
    }

    public void AttackHit()
    {
        int index = comboIndex - 1;

        AttackData[] attacks = isFallAttack ? player.fallAttacks : player.jumpAttacks;

        if (index < 0 || index >= attacks.Length)
        {
            Debug.LogWarning($"잘못된 공중 공격 인덱스: {index}");
            return;
        }

        player.ApplyAttack(attacks[index]);
    }

    public void AttackEnd()
    {
        isAttackFinished = true;
    }

    public override void Exit()
    {
        base.Exit();

        player.rigidbody2D.gravityScale = originalGravityScale;
        player.animator.SetInteger("ComboIndex", 0);
        player.animator.SetBool("IsFallAttack", false);
    }
}
