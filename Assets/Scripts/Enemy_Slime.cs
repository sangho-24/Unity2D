using UnityEngine;

public class Enemy_Slime : Enemy
{
    [Header("Charge Attack")]
    [SerializeField, Min(0f)] private float chargeRange = 5f;
    [SerializeField, Min(0f)] private float chargeHeight = 0.8f;
    [SerializeField, Min(0f)] private float chargeCooldown = 3f;
    private float nextChargeTime;
    [field: SerializeField, Min(0f)] public float chargeSpeed { get; private set; } = 20f;
    [field: SerializeField, Min(0f)] public float recoveryTime { get; private set; } = 0.2f;

    private State_Slime_ChargeAttack chargeAttackState;
    protected override void Awake()
    {
        base.Awake();

        idleState = new State_Enemy_Idle(this, stateMachine, "Idle");
        moveState = new State_Enemy_Move(this, stateMachine, "Move");
        hitState = new State_Enemy_Hit(this, stateMachine, "Hit");
        // 일단 모션 재사용이라 Move변수 사용
        chaseState = new State_Enemy_Chase(this, stateMachine, "Move");
        chargeAttackState = new State_Slime_ChargeAttack(this, stateMachine, "ChargeAttack");

        deadState = new State_Enemy_Dead(this, stateMachine, "Dead");
    }
    void Start()
    {
        stateMachine.ChangeState(idleState);
        //StartCoroutine(한글함수());
    }



    public override bool TryStartAttack()
    {
        if (!isGrounded || !HasTarget() || Time.time < nextChargeTime)
        {
            return false;
        }

        Vector2 delta = target.transform.position - transform.position;
        if (Mathf.Abs(delta.x) > chargeRange || Mathf.Abs(delta.y) > chargeHeight)
        {
            return false;
        }

        if (HasWall(facingDirection))
        {
            return false;
        }

        nextChargeTime = Time.time + chargeCooldown;
        stateMachine.ChangeState(chargeAttackState);
        return true;
    }



    public bool IsChargeBlocked(int direction)
    {
        return HasWall(direction);
    }
    //private IEnumerator 한글함수()
    //{
    //    yield return new WaitForSeconds(3f);
    //    stateMachine.ChangeState(basicAttackState);
    //}

}
