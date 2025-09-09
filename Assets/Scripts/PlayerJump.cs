using UnityEngine;

public class PlayerJump : PlayerBaseState
{
    public float jumpForce = 2f;
    public float WalkingJumpForce = 7f;

    public PlayerJump(PlayerStateMachine currentContext) : base(currentContext) { }

    public override void EnterState()
    {
        Debug.Log("Entered Jump State");
    }

    public override void UpdateState()
    {
        if (context.IsJumping && context.IsGrounded)
        {
            Jump();
            context.IsGrounded = false; // Prevent multiple jumps until grounded again

        }
        CheckSwitchStates();
    }

    public override void ExitState() { }

    public override void CheckSwitchStates()
    {
        if (context.IsGrounded)
        {
            context.SetState(context.idleState);
        }
        else if (context._2DmovementInput != Vector2.zero)
        { 
            context.SetState(context.walkState);
        }
    }

    void Jump()
    {
        if (context._2DmovementInput != Vector2.zero)
        {
            context.playerRb.AddForce(Vector2.up * WalkingJumpForce, ForceMode2D.Impulse);    
        }
        else
        {
            context.playerRb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }
}
