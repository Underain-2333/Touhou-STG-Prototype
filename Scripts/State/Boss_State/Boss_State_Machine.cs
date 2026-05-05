using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss_State_Machine 
{
    public Boss_State CurrentState { get; private set; }

    #region Function

    public void InitializeState(Boss_State _startState)
    {
        CurrentState = _startState;
        CurrentState.Enter();
    }

    public void ChangeState(Boss_State _newState)
    {
        CurrentState.Exit();
        CurrentState = _newState;
        CurrentState.Enter();
    }
    #endregion
}
