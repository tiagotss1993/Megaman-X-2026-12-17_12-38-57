
using UnityEngine;

public enum XState
{
    Idle,
    Running,
    Jumping,
    Falling,
    Dashing,
    WallSliding,
    WallJumping,
    Hurt,
    Dead
}

public class XStateMachine : MonoBehaviour
{
    public XState CurrentState { get; private set; }

    public void ChangeState(XState newState)
    {
        if (CurrentState == newState)
            return;

        CurrentState = newState;

        Debug.Log("X State: " + CurrentState);
    }

    public bool IsInState(XState state)
    {
        return CurrentState == state;
    }
}
