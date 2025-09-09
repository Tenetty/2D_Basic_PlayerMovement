using UnityEngine;

public class PlayerWalk : PlayerBaseState
{
    public float walkSpeed = 10f;
    public PlayerWalk(PlayerStateMachine currentContext) : base(currentContext) { }

    public override void EnterState()
    {
        Debug.Log("Entered Walk State");
    }

    public override void UpdateState()
    {
        if (context._2DmovementInput != Vector2.zero)
        {
    // Keep the Y velocity intact
            context.playerRb.velocity = new Vector2(context._2DmovementInput.x * walkSpeed, context.playerRb.velocity.y);

    // Flip player
            context.transform.rotation = Quaternion.Euler(0f, context._2DmovementInput.x > 0 ? 0f : 180f, 0f);

    // Set animation
            context.playerAnimator.SetBool("IsRunning", true);
        }
        else
        {
    // Stop horizontal movement but keep vertical velocity
            context.playerRb.velocity = new Vector2(0f, context.playerRb.velocity.y);
            context.playerAnimator.SetBool("IsRunning", false);
    }

        CheckSwitchStates();
    }

    public override void ExitState() { }

    public override void CheckSwitchStates()
    {
        if (context._2DmovementInput == Vector2.zero)
        {
            context.SetState(context.idleState);
            context.playerAnimator.SetBool("IsRunning", false);
        }
        else if (context.IsAttacking)
        {
            context.SetState(context.attackState);
            context.playerAnimator.SetBool("IsRunning", false);
        }
        else if (context.IsJumping && context.IsGrounded)
        {
            context.SetState(context.jumpState);
        }
    }
}
