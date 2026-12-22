using UnityEngine;

public class PlayerAnimationEvents : MonoBehaviour
{
    private Player player;

    private void Awake()
    {
        player = GetComponentInParent<Player>();
    }

    // 공격 종류 늘어나면 매개변수로 데미지, 범위 등 받아서 처리하면 좋을듯
    // 그대로 사용하려면 스테이트도 처리해야함. (basicAttackState / airAttackState 등)
    public void AttackHit()
    {
        if (player.stateMachine.currentState is IAttackState attackState)
        {
            attackState.AttackHit();
        }
    }

    public void AttackEnd()
    {
        if (player.stateMachine.currentState is IAttackState attackState)
        {
            attackState.AttackEnd();
        }
    }
}