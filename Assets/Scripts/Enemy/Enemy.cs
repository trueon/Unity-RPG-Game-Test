using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Enemy : Entity
{
    public Enemy_IdleState idleState;
    public Enemy_MoveState moveState;
    public Enemy_AttackState attackState;
    public Enemy_BattleState battleState;
    public Enemy_DeadState deadState;
    public Enemy_StunnedState stunnedState;

    [Header("Movement Details")]
    public float idleTime = 2;
    public float moveSpeed = 1.4f;
    [Range(0, 2)]
    public float moveAnimSpeedMultiplier = 1;

    [Header("Stunned State Details")]
    [SerializeField] protected bool canBeStunned;
    public float stunnedDuration = 1;
    public Vector2 stunnedVelocity = new Vector2(7, 7);

    [Header("Battle Details")]
    public float battleMoveSpeed = 3;
    public float attackDistance = 2;
    public float battleTimeDuration = 5;
    public float minRetreatDistance = 1;
    public float maxYDistanceDeviation = 1;
    public float endBattleDistanceY = 5;
    public Vector2 retreatVelocity;

    [Header("Player Detection")]
    [SerializeField] private LayerMask whatIsPlayer;
    [SerializeField] private Transform playerCheck;
    [SerializeField] private float playerCheckDistance = 10;
    public Transform player { get; private set; }

    [Header("Groundcheck Details")]
    [SerializeField] private float groundCheckDistance;

    protected override void Awake()
    {
        base.Awake();
    }

    // coroutine that slows down the enemy if inflicted with a status effect like cold
    protected override IEnumerator SlowDownEntityCo(float duration, float slowMultiplier)
    {
        float speedMultiplier = 1 - slowMultiplier;

        float originalMoveSpeed;
        float originalBattleSpeed;
        float originalAnimSpeed;

        if (!hasBeenSlowed)
        {
            originalMoveSpeed = moveSpeed;
            originalBattleSpeed = battleMoveSpeed;
            originalAnimSpeed = anim.speed;
        }
        else
        {
            originalMoveSpeed = moveSpeed / speedMultiplier;
            originalBattleSpeed = battleMoveSpeed / speedMultiplier;
            originalAnimSpeed = anim.speed / speedMultiplier;
        }

        if (GetComponent<Entity_StatusHandler>().currentEffect != ElementType.Ice)
        {
            moveSpeed *= speedMultiplier;
            battleMoveSpeed *= speedMultiplier;
            anim.speed *= speedMultiplier;

            hasBeenSlowed = true;
        }

        yield return new WaitForSeconds(duration);

        moveSpeed = originalMoveSpeed;
        battleMoveSpeed = originalBattleSpeed;
        anim.speed = originalAnimSpeed;

        hasBeenSlowed = false;
    }

    // slows the enemy for a set amount of time
    public override void SlowDownEntity(float duration, float slowMultiplier)
    {
        base.SlowDownEntity(duration, slowMultiplier);
    }

    // when enabled, the enemy may get parried when attacked so that they are stunned
    public void EnableCounterWindow(bool enable) => canBeStunned = enable;

    // transitions the enemy into the dead state
    public override void EntityDeath()
    {
        base.EntityDeath();

        stateMachine.ChangeState(deadState);
    }

    // tries to enter the battle state, failing if it's already in it or currently attacking
    public void TryEnterBattleState(Transform player) 
    {
        if (stateMachine.currentState == battleState || stateMachine.currentState == attackState)
            return;

        this.player = player;
        stateMachine.ChangeState(battleState);
    }

    // moves the enemy back to the idle state if the player is killed
    private void HandlePlayerDeath()
    {
        stateMachine.ChangeState(idleState);
    }

    // used to get the transform of the player for tracking purposes
    public Transform GetPlayerReference()
    {
        if (player == null)
            player = PlayerDetected().transform;

        return player;
    }

    // ensures enemy doesn't run off of ledges unless in battle state
    public override void HandleCollisionDetection()
    {
        base.HandleCollisionDetection();
        isGrounded = Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckDistance, whatIsGround);
    }

    // determines if player is in line of sight based on playerCheckDistance
    public RaycastHit2D PlayerDetected()
    {
        RaycastHit2D hit = Physics2D.Raycast(playerCheck.position, Vector2.right * facingDirection, playerCheckDistance, whatIsPlayer | whatIsGround);

        if (hit.collider == null || hit.collider.gameObject.layer != LayerMask.NameToLayer("Player"))
            return default;

        return hit;
    }

    // quality of life visuals for debugging raycasting
    public override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        // ground check override - red color
        Gizmos.DrawLine(groundCheck.position, groundCheck.position - new Vector3(0, groundCheckDistance));

        // player check override - yellow color
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(playerCheck.position, new Vector3(playerCheck.position.x + facingDirection * playerCheckDistance, playerCheck.position.y));

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(playerCheck.position, new Vector3(playerCheck.position.x + facingDirection * attackDistance, playerCheck.position.y));

        Gizmos.color = Color.green;
        Gizmos.DrawLine(playerCheck.position, new Vector3(playerCheck.position.x + facingDirection * minRetreatDistance, playerCheck.position.y));
    }

    private void OnEnable()
    {
        Player.OnPlayerDeath += HandlePlayerDeath;
    }

    private void OnDisable()
    {
        Player.OnPlayerDeath -= HandlePlayerDeath;
    }
}
