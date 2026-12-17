using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public PlayerState currentState;
    public PlayerIdleState idleState;
    public PlayerJumpState jumpState;
    public PlayerMoveState moveState;
    public PlayerCrouchState crouchState;
    public PlayerDamagedState damagedState;
    public PlayerDeathState deathState;
    public PlayerSlideState slideState;
    public PlayerAttackState attackState;

    [Header("Core Component")]
    public Combat combat;
    public Damage damage;

    [Header("Combat Data")]
    public bool isAttacking;

    [Header ("Components")]
    public Rigidbody2D rb;
    public PlayerInput playerInput;
    public Animator animation;
    public CapsuleCollider2D playerCollider;

    [Header ("Movement Variables")]
    public float normalSpeed;
    public float sprintSpeed;
    public float jumpForce;
    public float jumpCutMultiplier = .5f;
    public float normalGravity;
    public float fallGravity;
    public float jumpGravity;

    public int facingDirection = 1;

    //input
    public Vector2 moveInput;
    public bool CanMove = false;
    public bool sprintPressed;
    public bool jumpPressed;
    public bool jumpReleased;
    public bool attackPressed;
    public bool slidePressed;

    [Header ("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius;
    public LayerMask groundLayer;
    public bool isGrounded;

    [Header("Crouch Check")]
    public Transform headCheck;
    public float headCheckRadius = .2f;

    [Header("Slide Settings")]
    public float slideDuration = .6f;
    public float slideSpeed = 12;
    public float slideStopDuration = .15f;
    public float slideCooldown = 1f;

    public float slideHeight;
    public Vector2 slideOffset;
    public float normalHeight;
    public Vector2 normalOffset;

    private bool isSlide;
    private bool slideInputLocked;
    public float slideTimer;
    private float slideStopTimer;
    public float slideCooldownTimer;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (animation == null)
            animation = GetComponent<Animator>();

        if (playerInput == null)
            playerInput = GetComponent<PlayerInput>();

        if (playerCollider == null)
            playerCollider = GetComponent<CapsuleCollider2D>();

        idleState = new PlayerIdleState(this);
        jumpState = new PlayerJumpState(this);
        moveState = new PlayerMoveState(this);
        crouchState = new PlayerCrouchState(this);
        slideState = new PlayerSlideState(this);

        damagedState = new PlayerDamagedState(this);
        deathState = new PlayerDeathState(this);
        attackState = new PlayerAttackState(this);
    }

    private void Start()
    {
        rb.gravityScale = normalGravity;

        ChangeState(idleState);
    }

    void Update()
    {
        if (currentState != null)
            currentState.Update();
            
        if (slideCooldownTimer > 0)
            slideCooldownTimer -= Time.deltaTime;
        
        if (currentState != slideState)
            Flip();

        HandleAnimation();
    }

    void FixedUpdate()
    {
        if (!CanMove)
        return;

        if (currentState != null)
            currentState.FixedUpdate();
            
        CheckGrounded();
    }

    public void ChangeState(PlayerState newState)
    {
        if(currentState != null)
            currentState.Exit();

        currentState = newState;
        currentState.Enter();
    }

    public void SetColliderNormal()
    {
        playerCollider.size = new Vector2(playerCollider.size.x, normalHeight);
        playerCollider.offset = normalOffset;
    }

    public void SetColliderSlide()
    {
        playerCollider.size = new Vector2(playerCollider.size.x, slideHeight);
        playerCollider.offset = slideOffset;
    }

    public void ApplyVariableGravity()
    {
        if(rb.linearVelocity.y < -0.1f ) //turun
        {
            rb.gravityScale = fallGravity;
        }
        else if (rb.linearVelocity.y > 0.1f) //naik
        {
            rb.gravityScale = jumpGravity;
        }
        else
        {
            rb.gravityScale = normalGravity;
        }
    }

    void CheckGrounded()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    public bool CheckForCeiling()
    {
        return Physics2D.OverlapCircle(headCheck.position, headCheckRadius, groundLayer);
    }

    void HandleAnimation()
    {
        bool isCrouch = animation.GetBool("isCrouch");

        animation.SetBool("isGrounded", isGrounded);
        
        animation.SetFloat("yVelocity", rb.linearVelocity.y);

    }

    void Flip()
    {
        if(currentState == deathState)
            return;

        if(moveInput.x > 0.1f)
        {
            facingDirection = 1;
        }
        else if(moveInput.x < -0.1f)
        {
            facingDirection = -1;
        }
        transform.localScale = new Vector3(facingDirection, 1, 1);
    }

    public void AttackAnimationFinished()
    {
        currentState.AttackAnimationFinished();
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnRun (InputValue value)
    {
        sprintPressed = value.isPressed;
    }

    public void OnSlide (InputValue value)
    {
        slidePressed = value.isPressed;
    }

    public void OnAttack(InputValue value)
    {
        attackPressed = value.isPressed;
    } 

    public void OnJump(InputValue value)
    {
        if(value.isPressed)
        {
            jumpPressed = true;
            jumpReleased = false;
        }
        else //kalo tombol dilepas
        {
            jumpReleased = true;
        }
    }

    private void OnGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(headCheck.position, headCheckRadius);
    }
}
