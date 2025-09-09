using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerStateMachine : MonoBehaviour
{
    //-------------------------------------------Player States------------------------------------//
    public PlayerBaseState currentState;
    public PlayerIdle idleState;
    public PlayerWalk walkState;
    public PlayerAttack attackState;
    public PlayerJump jumpState;
    //-------------------------------------------Player States------------------------------------//

    //-------------------------------------------Movement Inputs------------------------------------//
    public Vector2 _2DmovementInput;
    public bool IsAttacking;
    public bool IsJumping;
    public bool IsGrounded;
    //-------------------------------------------Movement Inputs------------------------------------//

    //------------------------------------------Player Attack Settings-------------------------------//
    public LayerMask enemyLayer;
    //------------------------------------------Player Attack Settings-------------------------------//

    //------------------------------------------Player Needed Components-------------------------------//
    InputSystem inputSystem;
    public Animator playerAnimator;
    public Rigidbody2D playerRb;
    //------------------------------------------Player Needed Components-------------------------------//

    void Awake()
    {
        // Get components
        playerRb = GetComponent<Rigidbody2D>();
        inputSystem = new InputSystem();
        playerAnimator = GetComponent<Animator>();

        // Initialize states
        walkState = new PlayerWalk(this);
        idleState = new PlayerIdle(this);
        attackState = new PlayerAttack(this);
        jumpState = new PlayerJump(this);

        // Input bindings
        inputSystem.Movement.Walk.performed += ctx => _2DmovementInput = ctx.ReadValue<Vector2>();
        inputSystem.Movement.Walk.canceled += ctx => _2DmovementInput = Vector2.zero;

        inputSystem.Attack.Swing.performed += ctx => IsAttacking = true;
        inputSystem.Attack.Swing.canceled += ctx => IsAttacking = false;

        inputSystem.Movement.Jump.performed += ctx => IsJumping = true;
        inputSystem.Movement.Jump.canceled += ctx => IsJumping = false;
    }

    void Start()
    {
        SetState(idleState);
    }

    void Update()
    {
        Grounded(); // continuously check if player is grounded
        currentState.UpdateState();
    }

    public void SetState(PlayerBaseState state)
    {
        if (currentState != null)
            currentState.ExitState();

        currentState = state;
        currentState.EnterState();
    }

    private void OnEnable()
    {
        inputSystem.Enable();
    }

    private void OnDisable()
    {
        inputSystem.Disable();
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Vector3 attackOrigin = transform.position + new Vector3(1.5f, 2.5f, 0f); // same as attack script
        Gizmos.DrawWireSphere(attackOrigin, 1.5f);
        // Ray origin
        Vector3 origin = transform.position;

     // Ray direction and length (same as your Grounded check)
        Vector3 direction = Vector2.down;
        float distance = 0.5f;

    // Draw the ray in the Scene view
        Gizmos.color = Color.green;
        Gizmos.DrawLine(origin, origin + direction * distance);

    // Optional: draw a small sphere at the end to visualize the hit point
        Gizmos.DrawSphere(origin + direction * distance, 0.05f);
    }

    // -------------------- Changed: added else to reset IsGrounded --------------------
    void Grounded()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 0.5f, LayerMask.GetMask("Ground"));
        IsGrounded = hit.collider != null;
    }
    
}
