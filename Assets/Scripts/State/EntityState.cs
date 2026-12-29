public abstract class EntityState
{
    protected readonly Entity entity;
    protected readonly StateMachine stateMachine;
    protected readonly string animBoolName;
    public virtual bool HasSuperArmor => false;
    protected EntityState(Entity entity, StateMachine stateMachine, string animBoolName)
    {
        this.entity = entity;
        this.stateMachine = stateMachine;
        this.animBoolName = animBoolName;
    }

    public virtual void Enter()
    {
        entity.animator.SetBool(animBoolName, true);
    }

    public virtual void Update()
    {
    }

    public virtual void Exit()
    {
        entity.animator.SetBool(animBoolName, false);
    }
}