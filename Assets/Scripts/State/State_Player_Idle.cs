public class State_Player_Idle : State_Player_Grounded
{
    public State_Player_Idle(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();
        // 공중으로 전이되었다면 이중전이 방지. 베이스에서 하면 base.Update()가 리턴되어 계속 진행됨.
        if (stateMachine.currentState != this)
        {
            return;
        }
        if (player.hasMoveInput)
        {
            stateMachine.ChangeState(player.moveState);
        }

    }
}
