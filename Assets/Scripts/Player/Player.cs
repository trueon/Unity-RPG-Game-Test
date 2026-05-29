using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class Player : Entity
{
    public static event Action OnPlayerDeath;

    private UI ui;
    public PlayerInputSet input { get; private set; }

    public Player_SkillManager skillManager { get; private set; }

    #region player states
    public Player_IdleState idleState { get; private set; }
    public Player_MoveState moveState { get; private set; }
    public Player_JumpState jumpState { get; private set; }
    public Player_FallState fallState { get; private set; }
    public Player_WallSlideState wallSlideState { get; private set; }
    public Player_WallJumpState wallJumpState { get; private set; }
    public Player_DashState dashState { get; private set; }
    public Player_BasicAttackState basicAttackState { get; private set; }
    public Player_JumpAttackState jumpAttackState { get; private set; }
    public Player_DeadState deadState { get; private set; }
    public Player_CounterAttackState counterAttackState { get; private set; }
    #endregion

    [Header("Attack Details")]
    public Vector2[] attackVelocity;
    public float attackVelocityDuration = 0.1f;
    public float comboResetTime = 0.3f;
    private Coroutine queuedAttackCo;

    [Header("Movement Details")]
    public float moveSpeed;
    public float jumpForce;
    public float wallSlideSpeed;
    public Vector2 wallJumpForce;
    public float dashSpeed;
    [Space]
    public float dashTimer;
    public float wallJumpTimer;
    public float jumpTimer;

    public Vector2 moveInput { get; private set; }

    [Header("Groundcheck Details")]
    [SerializeField] private float groundCheckSizeY = 0.2f;
    [SerializeField] private float groundCheckSizeX;
    [SerializeField] private float groundCheckOffsetY;

    protected override void Awake()
    {
        base.Awake();
        
        ui = FindFirstObjectByType<UI>();
        input = new PlayerInputSet();
        skillManager = GetComponent<Player_SkillManager>();

        idleState = new Player_IdleState(this, stateMachine, "idle");
        moveState = new Player_MoveState(this, stateMachine, "move");
        jumpState = new Player_JumpState(this, stateMachine, "jumpFall");
        fallState = new Player_FallState(this, stateMachine, "jumpFall");
        wallSlideState = new Player_WallSlideState(this, stateMachine, "wallSlide");
        wallJumpState = new Player_WallJumpState(this, stateMachine, "jumpFall");
        dashState = new Player_DashState(this, stateMachine, "dash");
        basicAttackState = new Player_BasicAttackState(this, stateMachine, "basicAttack");
        jumpAttackState = new Player_JumpAttackState(this, stateMachine, "jumpAttack");
        deadState = new Player_DeadState(this, stateMachine, "dead");
        counterAttackState = new Player_CounterAttackState(this, stateMachine, "counterAttack");
    }

    public override void SlowDownEntity(float duration, float slowMultiplier)
    {
        base.SlowDownEntity(duration, slowMultiplier);
    }


    // terribly ugly code to handle how long the player should be slowed
    protected override IEnumerator SlowDownEntityCo(float duration, float slowMultiplier)
    {
        float speedMultiplier = 1 - slowMultiplier;

        float originalMoveSpeed;
        float originalJumpForce;
        float originalAnimSpeed;
        float originalDashSpeed;
        Vector2 originalWallJumpForce;
        Vector2[] originalAttackVelocity = new Vector2[attackVelocity.Length];

        if (!hasBeenSlowed)
        {
            originalMoveSpeed = moveSpeed;
            originalJumpForce = jumpForce;
            originalAnimSpeed = anim.speed;
            originalDashSpeed = dashSpeed;
            originalWallJumpForce = wallJumpForce;

            for (int i = 0; i < attackVelocity.Length; i++)
            {
                originalAttackVelocity[i] = attackVelocity[i];
            }
        }
        else
        {
            originalMoveSpeed = moveSpeed / speedMultiplier;
            originalJumpForce = jumpForce / speedMultiplier;
            originalAnimSpeed = anim.speed / speedMultiplier;
            originalDashSpeed = dashSpeed / speedMultiplier;
            originalWallJumpForce = wallJumpForce / speedMultiplier;
            originalAttackVelocity = new Vector2[attackVelocity.Length];


            for (int i = 0; i < attackVelocity.Length; i++)
            {
                originalAttackVelocity[i] = attackVelocity[i] / speedMultiplier;
            }
        }


        if (GetComponent<Entity_StatusHandler>().currentEffect != ElementType.Ice)
        {

            moveSpeed *= speedMultiplier;
            jumpForce *= speedMultiplier; 
            anim.speed *= speedMultiplier;
            wallJumpForce *= speedMultiplier;
            dashSpeed *= speedMultiplier;

            for (int i = 0; i < attackVelocity.Length; i++)
            {
                attackVelocity[i] *= speedMultiplier;
            }

            hasBeenSlowed = true;
        }

        
        
        yield return new WaitForSeconds(duration);

        moveSpeed = originalMoveSpeed;
        jumpForce = originalJumpForce;
        anim.speed = originalAnimSpeed;
        dashSpeed = originalDashSpeed;
        wallJumpForce = originalWallJumpForce;

        for (int i = 0; i < attackVelocity.Length; i++)
        {
            attackVelocity[i] = originalAttackVelocity[i];
        }

        hasBeenSlowed = false;
    }

    protected override void Start()
    {
        base.Start();
        stateMachine.Initialise(idleState);
    }

    public override void EntityDeath()
    {
        base.EntityDeath();

        OnPlayerDeath?.Invoke();
        stateMachine.ChangeState(deadState);
    }

    public void EnterAttackStateWithDelay()
    {
        if (queuedAttackCo != null)
            StopCoroutine(queuedAttackCo);

        queuedAttackCo = StartCoroutine(EnterAttackStateWithDelayCo());
    }

    private IEnumerator EnterAttackStateWithDelayCo()
    {
        yield return new WaitForEndOfFrame();
        stateMachine.ChangeState(basicAttackState);
    }

    // enables basic inputs like movement or skill usage
    private void OnEnable()
    {
        input.Enable();
        input.Player.Movement.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        input.Player.Movement.canceled += ctx => moveInput = Vector2.zero;

        input.Player.ToggleSkillTreeUI.performed += ctx => ui.ToggleSkillTreeUI();
        input.Player.Spell.performed += ctx => skillManager.shard.TryUseSkill();
    }

    private void OnDisable()
    {
        input.Disable();
    }

    public override void HandleCollisionDetection()
    {
        base.HandleCollisionDetection();
        isGrounded = Physics2D.BoxCast(groundCheck.position - new Vector3(0, groundCheckOffsetY), new Vector3(groundCheckSizeX, groundCheckSizeY), 0, Vector2.zero, 0, whatIsGround);
    }

    public override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        Gizmos.DrawWireCube(groundCheck.position - new Vector3(0, groundCheckOffsetY), new Vector3(groundCheckSizeX, groundCheckSizeY));
    } 
}
