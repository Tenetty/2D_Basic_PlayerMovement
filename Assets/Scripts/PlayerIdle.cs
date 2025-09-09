using UnityEngine;

public class PlayerIdle : PlayerBaseState
{
    public PlayerIdle(PlayerStateMachine currentContext) : base(currentContext) { }

    public override void EnterState()
    {
        Debug.Log("Entered Idle State");
        context.playerAnimator.SetBool("IsRunning", false);
    }

    public override void UpdateState()
    {
        CheckSwitchStates();
    }

    public override void ExitState() { }

    public override void CheckSwitchStates()
    {
        if (context._2DmovementInput != Vector2.zero)
        {
            context.SetState(context.walkState);
            context.playerAnimator.SetBool("IsRunning", true);
        }
        else if (context.IsAttacking)
        {
            context.SetState(context.attackState);
        }
        else if (context.IsJumping && context.IsGrounded)
        {
            context.SetState(context.jumpState);
        }
    }
}
