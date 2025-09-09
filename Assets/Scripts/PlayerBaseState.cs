using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class PlayerBaseState
{
    // Reference to the state machine context
    // This allows states to access shared data and methods
    // like player stats, movement methods, etc. by using the context variable.
    protected PlayerStateMachine context;

    public PlayerBaseState(PlayerStateMachine currentContext)
    {
        context = currentContext;
    }

    public abstract void EnterState();
    public abstract void UpdateState();
    public abstract void ExitState();
    public abstract void CheckSwitchStates();

}
