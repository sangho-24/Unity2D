using UnityEngine;

public class EntityAnimationEvents : MonoBehaviour
{
    private Entity entity;

    private void Awake()
    {
        entity = GetComponentInParent<Entity>();
    }

    // 공격 종류 늘어나면 매개변수로 데미지, 범위 등 받아서 처리하면 좋을듯
    // 그대로 사용하려면 스테이트도 처리해야함. (basicAttackState / airAttackState 등)
    public void AttackHit()
    {
        if (entity.stateMachine.currentState is IAttackState attackState)
        {
            attackState.AttackHit();
        }
    }

    public void AttackEnd()
    {
        if (entity.stateMachine.currentState is IAttackState attackState)
        {
            attackState.AttackEnd();
        }
    }

    public void DeathEnd()
    {
        if (entity.stateMachine.currentState is IDeathState deathState)
        {
            deathState.DeathEnd();
        }
    }
}