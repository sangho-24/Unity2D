public class StateMachine
{
    public EntityState currentState { get; private set; }

    public void ChangeState(EntityState NewState)
    {
        if (NewState == currentState)
        {
            return;
        }
        if (currentState != null)
        {
            currentState.Exit();
        }
        currentState = NewState;
        if (currentState != null)
        {
            currentState.Enter();
        }
    }
}
