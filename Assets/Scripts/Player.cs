using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : Entity
{
    public Collider2D playerCollider => bodyCollider;

    public EntityState idleState { get; private set; }
    public EntityState moveState { get; private set; }
    public EntityState inAirState { get; private set; }
    public EntityState wallSlideState { get; private set; }
    public EntityState dashState { get; private set; }
    public State_Player_BasicAttack basicAttackState { get; private set; } // 함수 호출을 위해 자식타입 사용. 자식타입도 암시적 변환 되니까 괜춘
    public State_Player_AirAttack airAttackState { get; private set; }

    public float moveInput { get; private set; }
    public bool hasMoveInput => Mathf.Abs(moveInput) > 0.1f;
    public PlayerInputSet inputSet { get; private set; }

    [Header("Player Movement Settings")]
    [SerializeField] private float wallSlideSpeed = 2f;
    [field: SerializeField] public float dashSpeed { get; private set; } = 15f;
    // 재생시간 = 프레임 수 / 샘플링레이트 (5프레임 / 샘플링 속도 16 => 0.3125초)
    [field: SerializeField] public float dashDuration { get; private set; } = 0.3125f; // 5프레임 기준
    [SerializeField] private float dashCooldown = 1f;
    private float dashCooldownCounter;

    [Header("Jump Settings")]
    [field: SerializeField] public float jumpForce { get; private set; } = 10f;
    [SerializeField] private float coyoteTime = 0.1f;
    private float coyoteCounter;
    [SerializeField] private float wallCoyoteTime = 0.1f;
    private float wallCoyoteCounter;
    [SerializeField] private float jumpCutMultiplier = 0.5f;

    private float lastWallJumpDirection;
    private bool canJumpCut = false;
    [SerializeField] private float wallJumpSpeedX = 7f;
    [SerializeField] private float wallJumpControlLockTime = 0.12f;
    private float wallJumpControlLockCounter;

    private int wallDirection;        // 왼쪽 벽은 -1, 오른쪽 벽은 1, 없으면 0
    private int blockedWallDirection; // 방금 찬 벽은 한 번 떨어져야 다시 사용 가능
    private bool hasWallJumpMomentum;
    [SerializeField, Min(0.01f)] private float wallJumpDeceleration = 10f;

    private bool hasAirDash = true;
    private bool hasAirAttack = true;

    [SerializeField, Min(0)] private int maxAirJumps = 1;
    [SerializeField, Min(0f)] private float doubleJumpForce = 10f;
    private int remainingAirJumps;

    [Header("Attack Settings")]
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private Transform attackPoint;
    [field: SerializeField]
    public AttackData[] basicAttacks { get; private set; } = new AttackData[2];
    [field: SerializeField]
    public AttackData[] jumpAttacks { get; private set; } = new AttackData[2];

    [field: SerializeField]
    public AttackData[] fallAttacks { get; private set; } = new AttackData[2];

    private ContactFilter2D enemyFilter;
    private readonly List<Collider2D> hitColliders = new();
    private readonly HashSet<Enemy> damagedEnemies = new();
    [Header("Debug")]
    [SerializeField, Min(0)] private int attackGizmoIndex;
    private enum AttackGizmoMode
    {
        None,
        BasicAttack,
        JumpAttack,
        FallAttack
    }
    [SerializeField] private AttackGizmoMode attackGizmoMode;

    protected override void Awake()
    {
        base.Awake();

        idleState = new State_Player_Idle(this, stateMachine, "Idle");
        moveState = new State_Player_Move(this, stateMachine, "Move");
        inAirState = new State_Player_InAir(this, stateMachine, "InAir");
        wallSlideState = new State_Player_WallSlide(this, stateMachine, "WallSlide");
        dashState = new State_Player_Dash(this, stateMachine, "Dash");
        basicAttackState = new State_Player_BasicAttack(this, stateMachine, "BasicAttack");
        airAttackState = new State_Player_AirAttack(this, stateMachine, "AirAttack");

        inputSet = new PlayerInputSet();

        enemyFilter = new ContactFilter2D();
        enemyFilter.SetLayerMask(enemyLayer);
        enemyFilter.useTriggers = true;

        remainingAirJumps = maxAirJumps; // 공중에서 시작하는 경우 대비
    }

    void OnEnable()
    {
        inputSet.Player_Normal.MoveAction.performed += OnMove;
        inputSet.Player_Normal.MoveAction.canceled += OnMove;
        inputSet.Enable();
    }
    void OnDisable()
    {
        inputSet.Player_Normal.MoveAction.performed -= OnMove;
        inputSet.Player_Normal.MoveAction.canceled -= OnMove;
        inputSet.Disable();
        moveInput = 0f;
    }
    void OnDestroy()
    {
        inputSet.Dispose();
    }

    void Start()
    {
        stateMachine.ChangeState(idleState);
    }

    void Update()
    {
        CheckGround();
        dashCooldownCounter = Mathf.Max(0f, dashCooldownCounter - Time.deltaTime);
        if (isGrounded)
        {
            coyoteCounter = coyoteTime;
            remainingAirJumps = maxAirJumps;
            ResetWallMovement();
            hasAirDash = true;
            hasAirAttack = true;
        }
        else
        {
            coyoteCounter = Mathf.Max(0f, coyoteCounter - Time.deltaTime);
            wallJumpControlLockCounter = Mathf.Max(0f, wallJumpControlLockCounter - Time.deltaTime);
            wallCoyoteCounter = Mathf.Max(0f, wallCoyoteCounter - Time.deltaTime);
            UpdateWallContact();
        }
        if (stateMachine.currentState != null)
        {
            stateMachine.currentState.Update();
        }
        HandleJumpCut();
        animator.SetFloat("VerticalSpeed", rigidbody2D.linearVelocity.y);
    }

    private void JumpUp(float speedY)
    {
        // 낙하 중에도 항상 같은 높이로 뛰도록 Y 속도를 새로 지정한다.
        rigidbody2D.linearVelocity = new Vector2(rigidbody2D.linearVelocity.x, speedY);
        FinishJump();
    }

    private void FinishJump()
    {
        isGrounded = false;
        canJumpCut = true;
        coyoteCounter = 0f;
        wallCoyoteCounter = 0f;

    }

    public bool TryJump()
    {
        if (!inputSet.Player_Normal.JumpAction.WasPerformedThisFrame())
        {
            return false;
        }

        if (isGrounded || coyoteCounter > 0f)
        {
            JumpUp(jumpForce);
            return true;
        }

        if (TryWallJump())
        {
            return true;
        }

        if (remainingAirJumps <= 0)
        {
            return false;
        }

        remainingAirJumps--;
        JumpUp(doubleJumpForce);
        return true;
    }

    private bool TryWallJump()
    {
        if (wallDirection == 0 && wallCoyoteCounter <= 0f)
        {
            return false;
        }

        // 벽에서 떨어진 뒤에도 마지막으로 감지한 방향을 쓴다.
        float jumpDirection = wallDirection != 0 ? -wallDirection : lastWallJumpDirection;

        blockedWallDirection = wallDirection;
        wallDirection = 0; // 찬 벽을 다음 프레임에 이탈로 처리하지 않는다.
        wallJumpControlLockCounter = wallJumpControlLockTime;
        hasWallJumpMomentum = true;

        rigidbody2D.linearVelocity = new Vector2(jumpDirection * wallJumpSpeedX, jumpForce);
        if (isFacingRight != (jumpDirection > 0f))
        {
            Flip();
        }

        FinishJump();
        return true;
    }

    public bool TryAirAttack()
    {
        if (isGrounded || !hasAirAttack ||
            !inputSet.Player_Normal.BasicAttackAction.WasPerformedThisFrame())
        {
            return false;
        }

        hasAirAttack = false;
        return true;
    }

    public bool TryDash()
    {
        if (!inputSet.Player_Normal.DodgeAction.WasPerformedThisFrame())
        {
            return false;
        }

        if (dashCooldownCounter > 0f)
        {
            return false;
        }

        if (!isGrounded && !hasAirDash)
        {
            return false;
        }

        if (!isGrounded)
        {
            hasAirDash = false;
        }

        // 입력 있을 때, 방향전환. 없으면 바로 반환됨
        HandleFlip();

        dashCooldownCounter = dashCooldown;
        hasWallJumpMomentum = false;
        wallJumpControlLockCounter = 0f;
        wallCoyoteCounter = 0f;
        coyoteCounter = 0f;
        canJumpCut = false;

        return true;
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<float>();
    }
    public void MoveHorizontal(float speedXMultiplier = 1f, bool canFlip = true)
    {
        // 벽점프 직후에는 잠시 수평 이동을 막는다.
        if (!isGrounded && wallJumpControlLockCounter > 0f)
        {
            return;
        }
        Vector2 velocity = rigidbody2D.linearVelocity;

        // 벽점프 관성이 남아 있고 이동 입력이 없는 경우
        if (hasWallJumpMomentum && !isGrounded && !hasMoveInput)
        {
            // 현재 수평 속도를 서서히 0으로 감소
            velocity.x = Mathf.MoveTowards(velocity.x, 0f, wallJumpDeceleration * Time.deltaTime);

            // 감속이 완료되면 관성 해제
            if (velocity.x == 0f)
            {
                hasWallJumpMomentum = false;
            }
        }
        else
        {
            // 이동 입력이 들어오면 즉시 관성 해제
            hasWallJumpMomentum = false;

            velocity.x = moveInput * moveSpeed * speedXMultiplier;
        }
        rigidbody2D.linearVelocity = velocity;
        if (canFlip)
        {
            HandleFlip();
        }
    }

    private void HandleJumpCut()
    {
        if (!canJumpCut)
            return;

        if (isGrounded || rigidbody2D.linearVelocity.y <= 0f)
        {
            canJumpCut = false;
            return;
        }

        if (inputSet.Player_Normal.JumpAction.WasReleasedThisFrame())
        {
            rigidbody2D.linearVelocity = new Vector2(rigidbody2D.linearVelocity.x, rigidbody2D.linearVelocity.y * jumpCutMultiplier);
            canJumpCut = false;
        }
    }

    public void HandleFlip()
    {
        if (Mathf.Abs(moveInput) <= 0.1f)
        {
            return;
        }

        if (isFacingRight != (moveInput > 0f))
        {
            Flip();
        }
    }

    private void UpdateWallContact()
    {
        bool left = HasWall(-1);
        bool right = HasWall(1);

        // 같은 벽에서 연속 발동만 막는다. 반대쪽 벽은 즉시 사용할 수 있다.
        if ((blockedWallDirection == -1 && !left) ||
            (blockedWallDirection == 1 && !right))
        {
            blockedWallDirection = 0;
        }

        wallDirection = 0;

        if (left && blockedWallDirection != -1)
        {
            wallDirection = -1;
        }
        if (right && blockedWallDirection != 1)
        {
            // 양쪽이 모두 가까우면 입력 방향, 무입력이면 바라보는 방향을 우선한다.
            if (wallDirection == 0 || (hasMoveInput ? moveInput > 0f : isFacingRight))
            {
                wallDirection = 1;
            }
        }
    }

    public bool IsPressingIntoWall()
    {
        return wallDirection != 0
            && hasMoveInput
            && moveInput * wallDirection > 0f
            && facingDirection == wallDirection;
    }
    private void ResetWallMovement()
    {
        wallDirection = 0;
        blockedWallDirection = 0;
        wallCoyoteCounter = 0f;
        wallJumpControlLockCounter = 0f;
        hasWallJumpMomentum = false;
    }
    public void ApplyWallSlide()
    {
        hasWallJumpMomentum = false;
        wallJumpControlLockCounter = 0f;

        lastWallJumpDirection = -wallDirection;
        wallCoyoteCounter = wallCoyoteTime;

        float speedY = Mathf.Max(rigidbody2D.linearVelocity.y, -wallSlideSpeed);
        rigidbody2D.linearVelocity = new Vector2(0f, speedY);
    }

    public void ApplyAttack(AttackData data)
    {

        if (data == null || attackPoint == null)
        {
            Debug.LogWarning("공격 데이터 없음.");
            return;
        }

        Vector2 center = attackPoint.TransformPoint(data.attackOffset);
        Rect rect = GetAttackRect(data, center);

        // 공격 범위가 전부 잘려나간 경우
        if (rect.width <= 0f || rect.height <= 0f)
        {
            return;
        }

        Physics2D.OverlapCircle(center, data.attackRadius, enemyFilter, hitColliders);
        damagedEnemies.Clear();

        foreach (Collider2D hitCollider in hitColliders)
        {
            // 절삭된 공격 범위 검사
            if (!IsInAttackRange(hitCollider, rect))
            {
                continue;
            }

            Enemy enemy = hitCollider.GetComponentInParent<Enemy>();

            // 동일 몬스터 중복 타격 방지
            if (enemy != null && damagedEnemies.Add(enemy))
            {
                enemy.TakeDamage(data.attackDamage);
            }
        }
    }

    private void OnDrawGizmos()
    {
        DrawAttackGizmos();
        DrawGroundCheckGizmo();
    }

    // 전체 공격 범위 표시
    private void DrawAttackGizmos()
    {
        AttackData[] attacks = null;
        switch (attackGizmoMode)
        {
            case AttackGizmoMode.None:
                return;
            case AttackGizmoMode.BasicAttack:
                attacks = basicAttacks;
                break;
            case AttackGizmoMode.JumpAttack:
                attacks = jumpAttacks;
                break;
            case AttackGizmoMode.FallAttack:
                attacks = fallAttacks;
                break;
            default:
                break;
        }

        if (attackPoint == null || attacks == null || attacks.Length == 0)
            return;

        attackGizmoIndex = Mathf.Clamp(attackGizmoIndex, 0, attacks.Length - 1);

        for (int i = 0; i < attacks.Length; i++)
        {
            AttackData data = attacks[i];

            if (data == null)
                continue;

            Gizmos.color = i == attackGizmoIndex ? Color.red : Color.yellow;

            DrawAttackGizmo(data);
        }
    }

    // 개별 공격 범위 그리기
    private void DrawAttackGizmo(AttackData data)
    {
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
