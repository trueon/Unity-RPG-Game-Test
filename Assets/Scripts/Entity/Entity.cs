using System;
using System.Collections;
using UnityEngine;

public class Entity : MonoBehaviour
{
    public event Action OnFlipped;

    public Animator anim { get; private set; }
    public Entity_Stats stats { get; private set; }
    public Rigidbody2D rb { get; private set; }

    protected StateMachine stateMachine;
   
    private bool isFacingRight = true;
    public int facingDirection = 1;

    [Header("Collision Detection")]
    [SerializeField] protected LayerMask whatIsGround;
    [SerializeField] protected Transform groundCheck;
    [SerializeField] private Transform primaryWallCheck;
    [SerializeField] private Transform secondaryWallCheck;
    [SerializeField] private float wallCheckDistance;

    public bool isWallDetected;
    public bool isGrounded;

    //condition variables
    private bool isKnocked;
    private Coroutine knockbackCo;
    private Coroutine slowDownCo;
    protected bool hasBeenSlowed = false;


    // initializes basic components all entities have
    protected virtual void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        stats = GetComponent<Entity_Stats>();
        stateMachine = new StateMachine();
    }

    protected virtual void Start()
    {
        
    }

    protected virtual void Update()
    {
        HandleCollisionDetection();
        stateMachine.UpdateActiveState();
    }

    // template for entity death
    public virtual void EntityDeath()
    {

    }
    
    // template for entities that can be slowed
    public virtual void SlowDownEntity(float duration, float slowMultiplier)
    {
        if (slowDownCo != null)
            StopCoroutine(slowDownCo);

        slowDownCo = StartCoroutine(SlowDownEntityCo(duration, slowMultiplier));
    }

    // template for entities that can be slowed
    protected virtual IEnumerator SlowDownEntityCo(float duration, float slowMultiplier)
    {
        yield return null;
    }

    public void CallAnimationTrigger()
    {
        stateMachine.currentState.CallAnimationTrigger();
    }

    // makes the entity receive knockback
    public void ReceiveKnockback(Vector2 knockback, float duration)
    {
        if (knockbackCo != null)
            StopCoroutine(knockbackCo);

        knockbackCo = StartCoroutine(KnockbackCo(knockback, duration));
    }

    // coroutine for how long the entity is knocked back
    private IEnumerator KnockbackCo(Vector2 knockback, float duration)
    {
        isKnocked = true;
        rb.linearVelocity = knockback;

        yield return new WaitForSeconds(duration);

        rb.linearVelocity = Vector2.zero;
        isKnocked = false;
    }

    // sets velocity of the entity
    public void SetVelocity(float xVelocity, float yVelocity)
    {
        if (isKnocked)
            return;

        rb.linearVelocity = new Vector2(xVelocity, yVelocity);
        HandleFlip(xVelocity);
    }


    // flips the entity 180 degrees
    public void Flip()
    {
        transform.Rotate(0, 180, 0);
        isFacingRight = !isFacingRight;
        facingDirection = -facingDirection;

        OnFlipped?.Invoke();
    }

    // flips the entity if they turn around
    public void HandleFlip(float xVelocity)
    {
        if (xVelocity > 0 && !isFacingRight)
            Flip();
        else if (xVelocity < 0 && isFacingRight)
            Flip();
    }

    // determines if walls are detected in front of the entity
    public virtual void HandleCollisionDetection()
    {
        if (secondaryWallCheck != null)
        {
            isWallDetected = Physics2D.Raycast(primaryWallCheck.position, Vector2.right, wallCheckDistance * facingDirection, whatIsGround)
                          && Physics2D.Raycast(secondaryWallCheck.position, Vector2.right, wallCheckDistance * facingDirection, whatIsGround);

        }
        else
            isWallDetected = Physics2D.Raycast(primaryWallCheck.position, Vector2.right, wallCheckDistance * facingDirection, whatIsGround);
    }

    // quality of life visual for debugging raycasts
    public virtual void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(primaryWallCheck.position, primaryWallCheck.position + new Vector3(wallCheckDistance * facingDirection, 0));

        if (secondaryWallCheck != null)
            Gizmos.DrawLine(secondaryWallCheck.position, secondaryWallCheck.position + new Vector3(wallCheckDistance * facingDirection, 0));
    }
}
