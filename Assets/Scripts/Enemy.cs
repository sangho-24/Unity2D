using UnityEngine;

public class Enemy : Entity
{
    public EnemyState idleState { get; protected set; }
    public EnemyState moveState { get; protected set; }
    public EnemyState basicAttackState { get; protected set; }
    public State_Enemy_Hit hitState { get; protected set; }

    [Header("Enemy Settings")]
    [field: SerializeField] public float idleDuration { get; private set; } = 2f;

    [Header("Combat Settings")]
    [SerializeField, Min(0)] private int contactDamage = 1;


    void Update()
    {
        CheckGround();
        if (stateMachine.currentState != null)
        {
            stateMachine.currentState.Update();
        }
    }

    public bool ShouldTurn()
    {
        // º® °Ë»ç
        if (HasWall(facingDirection))
        {
            return true;
        }

        // ¹Ù´Ú °Ë»ç
        Bounds bounds = bodyCollider.bounds;
        float ahead = moveSpeed * Time.fixedDeltaTime + 0.02f;
        float checkX = bounds.center.x + facingDirection * (bounds.extents.x + ahead);

        return !HasGround(checkX);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryContactDamage(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryContactDamage(collision);
    }

    private void TryContactDamage(Collision2D collision)
    {
        Player player = collision.collider.GetComponentInParent<Player>();

        if (player != null)
        {
            player.TakeDamage(contactDamage, this);
        }
    }

    protected override void OnDamaged(Entity attacker)
    {
        hitState.SetKnockbackDirection(GetKnockbackDirection(attacker));

        if (stateMachine.currentState == hitState)
        {
            hitState.RefreshHit();
            return;
        }

        stateMachine.ChangeState(hitState);
    }

    protected override void Death()
    {
        Debug.Log($"{name} »ç¸Á");
        Destroy(gameObject);
    }
}
