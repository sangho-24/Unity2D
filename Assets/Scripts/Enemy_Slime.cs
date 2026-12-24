public class Enemy_Slime : Enemy
{
    protected override void Awake()
    {
        base.Awake();

        idleState = new State_Enemy_Idle(this, stateMachine, "Idle");
        moveState = new State_Enemy_Move(this, stateMachine, "Move");
        basicAttackState = new State_Enemy_BasicAttack(this, stateMachine, "BasicAttack");
        hitState = new State_Enemy_Hit(this, stateMachine, "Hit");
    }
    void Start()
    {
        stateMachine.ChangeState(idleState);
        //StartCoroutine(한글함수());
    }
    //private IEnumerator 한글함수()
    //{
    //    yield return new WaitForSeconds(3f);
    //    stateMachine.ChangeState(basicAttackState);
    //}

}
