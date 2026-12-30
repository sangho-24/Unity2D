using System.Collections.Generic;
using UnityEngine;

public class Enemy : Entity
{
    public EnemyState idleState { get; protected set; }
    public EnemyState moveState { get; protected set; }
    public EnemyState basicAttackState { get; protected set; }
    public State_Enemy_Hit hitState { get; protected set; }
    public EnemyState chaseState { get; protected set; }
    public EnemyState deadState { get; protected set; }

    [Header("Enemy Settings")]
    [field: SerializeField] public float idleDuration { get; private set; } = 2f;

    [Header("Combat Settings")]
    [SerializeField, Min(0)] private int contactDamage = 1;
    [field: SerializeField, Min(0f)] public float chaseSpeed { get; private set; } = 4.5f;

    [Header("Detection Settings")]
    [SerializeField] private bool isAggressive = true;
    [SerializeField] private Collider2D detectionArea;
    [SerializeField, Min(0f)] private float loseTargetWidth = 10f;
    [SerializeField, Min(0f)] private float loseTargetHeight = 3f;
    [SerializeField, Min(0f)] private float loseTargetDelay = 3f;
    private float loseTargetDelayCounter;

    private ContactFilter2D detectionFilter;
    private readonly List<Collider2D> detectedColliders = new();

    public Entity target { get; private set; }

    protected override void Awake()
    {
        base.Awake();

        detectionFilter = new ContactFilter2D();
        detectionFilter.SetLayerMask(targetLayer);
        detectionFilter.useTriggers = false;
    }

    void Update()
    {
        if (currentHP > 0)
        {
            CheckGround();
            UpdateTarget();
        }
        if (stateMachine.currentState != null)
        {
            stateMachine.currentState.Update();
        }
    }

    public bool ShouldTurn(float moveSpeed)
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
        if (currentHP <= 0)
        {
            return;
        }

        Player player = collision.collider.GetComponentInParent<Player>();

        if (player != null)
        {
            player.TakeDamage(contactDamage, this);
        }
    }

    protected override void OnDamaged(Entity attacker)
    {
        if (!HasTarget() && attacker != null && attacker != this)
        {
            target = attacker;
            loseTargetDelayCounter = loseTargetDelay;
        }

        if (HasSuperArmor)
        {
            fx.PlayHitFlash();
            return;
        }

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
        target = null;
        stateMachine.ChangeState(deadState);
    }

    private bool IsValidTarget(Entity candidate)
    {
        return candidate != null
            && candidate != this
            && candidate.isActiveAndEnabled
            && candidate.currentHP > 0;
    }

    public bool HasTarget()
    {
        return IsValidTarget(target);
    }

    private bool IsInPursuitRange(Entity candidate)
    {
        Vector2 delta = candidate.transform.position - transform.position;
        return Mathf.Abs(delta.x) <= loseTargetWidth
            && Mathf.Abs(delta.y) <= loseTargetHeight;
    }

    private void UpdateTarget()
    {
        if (!HasTarget())
        {
            target = null;
            loseTargetDelayCounter = loseTargetDelay;
            return;
        }

        if (IsInPursuitRange(target))
        {
            loseTargetDelayCounter = loseTargetDelay;
            return;
        }

        loseTargetDelayCounter -= Time.deltaTime;
        if (loseTargetDelayCounter <= 0)
        {
            target = null;
            loseTargetDelayCounter = loseTargetDelay;
        }
    }

    public bool TryDetectTarget()
    {
        if (HasTarget())
        {
            return true;
        }

        if (!isAggressive || detectionArea == null)
        {
            return false;
        }

        detectionArea.Overlap(detectionFilter, detectedColliders);
        foreach (Collider2D col in detectedColliders)
        {
            Entity candidate = col.GetComponentInParent<Entity>();
            if (!IsValidTarget(candidate) || !IsInPursuitRange(candidate))
            {
                continue;
            }

            target = candidate;
            loseTargetDelayCounter = loseTargetDelay;
            return true;
        }

        return false;
    }

    public virtual bool TryStartAttack()
    {
        return false;
    }

}
