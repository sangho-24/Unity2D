using UnityEngine;

public class State_Player_Move : State_Player_Grounded
{
    public State_Player_Move(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }
    public override void Update()
    {
        base.Update();
        if (stateMachine.currentState != this)
        {
            return;
        }
        if (!player.hasMoveInput)
        {
            stateMachine.ChangeState(player.idleState);
        }
        player.MoveHorizontal();
    }
}
