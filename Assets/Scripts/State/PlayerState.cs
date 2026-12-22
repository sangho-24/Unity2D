public abstract class PlayerState : EntityState
{
    protected readonly Player player;

    protected PlayerState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
        this.player = player;
    }
}