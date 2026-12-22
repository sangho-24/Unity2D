using UnityEngine;

public abstract class Entity : MonoBehaviour
{
    public Animator animator { get; private set; }
    public Rigidbody2D rigidbody2D { get; private set; }
    protected Collider2D bodyCollider { get; private set; }
    public StateMachine stateMachine { get; private set; }

    [Header("Movement Settings")]
    [field: SerializeField] public float moveSpeed { get; private set; } = 5f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckDistance = 0.1f;
    [SerializeField] private float wallCheckDistance = 0.04f;

    protected bool isFacingRight { get; private set; }
    public float facingDirection => isFacingRight ? 1f : -1f;
    public bool isGrounded { get; protected set; }

    [Header("Health")]
    [SerializeField] private int maxHP = 100;

    public int currentHP { get; private set; }

    protected virtual void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        rigidbody2D = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        stateMachine = new StateMachine();
        currentHP = maxHP;
    }

    public void Flip()
    {
        transform.Rotate(0f, 180f, 0f);
        isFacingRight = !isFacingRight;
    }

    protected void CheckGround()
    {
        Bounds bounds = bodyCollider.bounds;
        Vector2 origin = new Vector2(bounds.center.x, bounds.min.y + 0.05f);
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, groundCheckDistance + 0.05f, groundLayer);

        // 상승 중에는 발밑에 바닥이 가까워도 접지로 판단하지 않음.
        isGrounded = hit.collider != null
            && !hit.collider.isTrigger
            && hit.normal.y > 0.5f
            && rigidbody2D.linearVelocity.y <= 0.01f;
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

    protected bool TryApplyDamage(int damage)
    {
        if (currentHP <= 0 || damage <= 0)
        {
            return false;
        }

        currentHP = Mathf.Max(0, currentHP - damage);
        Debug.Log($"{name} 히트! HP: ({currentHP} / {maxHP})");
        return true;
    }

    protected Rect GetAttackRect(AttackData data, Vector2 center)
    {
        float radius = data.attackRadius;
        float diameter = radius * 2f;

        float left = data.leftCutRatio;
        float right = data.rightCutRatio;

        // 캐릭터가 뒤집히면 좌우 절삭 방향도 반전
        if (facingDirection > 0f)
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
}
