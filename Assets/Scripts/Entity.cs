using System.Collections.Generic;
using UnityEngine;

public abstract class Entity : MonoBehaviour
{
    public Animator animator { get; private set; }
    public Rigidbody2D rigidbody2D { get; private set; }
    protected Collider2D bodyCollider { get; private set; }
    public StateMachine stateMachine { get; private set; }
    public EntityFX fx { get; private set; }

    [Header("Movement Settings")]
    [field: SerializeField] public float moveSpeed { get; private set; } = 5f;
    [SerializeField] protected LayerMask groundLayer;
    [SerializeField] private float groundCheckDistance = 0.1f;
    [SerializeField] private float wallCheckDistance = 0.04f;

    protected bool isFacingRight { get; private set; }
    public int facingDirection => isFacingRight ? 1 : -1;
    public bool isGrounded { get; protected set; }

    [Header("Attack Settings")]
    [SerializeField] protected LayerMask targetLayer;
    [SerializeField] protected Transform attackPoint;
    private ContactFilter2D targetFilter;
    private readonly List<Collider2D> hitColliders = new();
    private readonly HashSet<Entity> damagedEntities = new();

    [Header("Combat Settings")]
    [field: SerializeField, Min(0f)] public float hitDuration { get; private set; } = 0.25f;
    [field: SerializeField] public Vector2 hitKnockback { get; private set; } = new Vector2(5f, 3f);
    private readonly HashSet<object> superArmorSources = new();
    public bool HasSuperArmor =>
        stateMachine.currentState?.HasSuperArmor == true || superArmorSources.Count > 0;

    [Header("Health")]
    [SerializeField] private int maxHP = 100;
    public int currentHP { get; private set; }

    protected virtual void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        rigidbody2D = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        fx = GetComponent<EntityFX>();
        stateMachine = new StateMachine();
        currentHP = maxHP;

        targetFilter = new ContactFilter2D();
        targetFilter.SetLayerMask(targetLayer);
        targetFilter.useTriggers = false;
    }

    public void Flip()
    {
        transform.Rotate(0f, 180f, 0f);
        isFacingRight = !isFacingRight;
    }

    protected void CheckGround()
    {
        isGrounded = HasGround(bodyCollider.bounds.center.x) && rigidbody2D.linearVelocity.y <= 0.01f;
    }

    protected bool HasGround(float xPos)
    {
        Bounds bounds = bodyCollider.bounds;

        Vector2 origin = new Vector2(xPos, bounds.min.y + 0.05f);

        RaycastHit2D hit = Physics2D.Raycast(
            origin, Vector2.down,
            groundCheckDistance + 0.05f, groundLayer);

        return hit.collider != null
            && !hit.collider.isTrigger
            && hit.normal.y > 0.5f;
    }

    protected bool HasWall(int direction)
    {
        Bounds bounds = bodyCollider.bounds;
        RaycastHit2D hit = Physics2D.Raycast(
            bounds.center, Vector2.right * direction,
            bounds.extents.x + wallCheckDistance, groundLayer);

        return hit.collider != null
            && !hit.collider.isTrigger
            && hit.normal.x * direction < -0.9f;
    }

    public void ApplyAttack(AttackData data)
    {
        if (data == null || attackPoint == null)
        {
            Debug.LogWarning("공격 데이터 또는 공격 지점 없음.");
            return;
        }

        Vector2 center = attackPoint.TransformPoint(data.attackOffset);
        Rect rect = GetAttackRect(data, center);

        // 공격 범위가 전부 잘려나간 경우
        if (rect.width <= 0f || rect.height <= 0f)
        {
            return;
        }

        Physics2D.OverlapCircle(
            center,
            data.attackRadius,
            targetFilter,
            hitColliders
        );

        damagedEntities.Clear();

        foreach (Collider2D hitCollider in hitColliders)
        {
            // 절삭된 공격 범위 검사
            if (!IsInAttackRange(hitCollider, rect))
            {
                continue;
            }

            Entity target = hitCollider.GetComponentInParent<Entity>();

            // 공격 대상이 없거나 자기 자신이면 제외
            if (target == null || target == this)
            {
                continue;
            }

            // 동일 대상 중복 타격 방지
            if (damagedEntities.Add(target))
            {
                target.TakeDamage(data.attackDamage, this);
            }
        }
    }

    public void TakeDamage(int damage, Entity attacker)
    {
        if (currentHP <= 0 || damage <= 0)
        {
            return;
        }

        if (!CanTakeDamage())
        {
            return;
        }

        currentHP = Mathf.Max(0, currentHP - damage);

        Debug.Log($"{name} 히트! HP: ({currentHP} / {maxHP})");

        if (currentHP <= 0)
        {
            Death();
            fx.PlayHitFlash();
            return;
        }
        OnDamaged(attacker);
    }
    protected virtual bool CanTakeDamage()
    {
        return true;
    }
    protected virtual void OnDamaged(Entity attacker)
    {
    }

    protected virtual void Death()
    {
    }

    public void AddSuperArmor(object source)
    {
        if (source != null)
        {
            superArmorSources.Add(source);
        }
    }

    public void RemoveSuperArmor(object source)
    {
        superArmorSources.Remove(source);
    }

    protected int GetKnockbackDirection(Entity attacker)
    {
        if (attacker == null)
        {
            return -facingDirection;
        }

        float difference = transform.position.x - attacker.transform.position.x;

        if (Mathf.Abs(difference) < 0.01f)
        {
            return -facingDirection;
        }

        return difference > 0f ? 1 : -1;
    }

    protected Rect GetAttackRect(AttackData data, Vector2 center)
    {
        float radius = data.attackRadius;
        float diameter = radius * 2f;

        float left = data.leftCutRatio;
        float right = data.rightCutRatio;

        // 캐릭터가 뒤집히면 좌우 절삭 방향도 반전
        if (facingDirection > 0)
        {
            (left, right) = (right, left);
        }

        return Rect.MinMaxRect(
            center.x - radius + diameter * left,
            center.y - radius + diameter * data.bottomCutRatio,
            center.x + radius - diameter * right,
            center.y + radius - diameter * data.topCutRatio
        );
    }

    protected static bool IsInAttackRange(Collider2D target, Rect rect)
    {
        Bounds bounds = target.bounds;

        return bounds.max.x >= rect.xMin
            && bounds.min.x <= rect.xMax
            && bounds.max.y >= rect.yMin
            && bounds.min.y <= rect.yMax;
    }

    // 바닥 감지 범위 그리기
    protected void DrawGroundCheckGizmo()
    {
        // 편집 모드에서도 표시하기 위해 직접 가져옴
        Collider2D col = GetComponent<Collider2D>();

        if (col == null)
            return;

        Vector3 origin = new Vector3(
            col.bounds.center.x,
            col.bounds.min.y + 0.05f,
            transform.position.z
        );

        Gizmos.color = Color.red;
        Gizmos.DrawLine(
            origin,
            origin + Vector3.down * (groundCheckDistance + 0.05f)
        );
    }

    protected void DrawAttackGizmo(AttackData data)
    {
        if (attackPoint == null || data == null)
            return;

        Vector2 center = attackPoint.TransformPoint(data.attackOffset);
        Rect rect = GetAttackRect(data, center);

        if (rect.width <= 0f || rect.height <= 0f)
            return;

        const int segments = 64;
        Vector2 previous = Vector2.zero;

        for (int i = 0; i <= segments; i++)
        {
            float angle = Mathf.PI * 2f * i / segments;

            Vector2 point = center + new Vector2(
                Mathf.Cos(angle),
                Mathf.Sin(angle)
            ) * data.attackRadius;

            // 상하좌우 절삭
            point.x = Mathf.Clamp(point.x, rect.xMin, rect.xMax);
            point.y = Mathf.Clamp(point.y, rect.yMin, rect.yMax);

            if (i > 0)
                Gizmos.DrawLine(previous, point);

            previous = point;
        }
    }
}
