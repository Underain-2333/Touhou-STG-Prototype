using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_State_Machine
{
    public Enemy_State CurrentState { get; private set; }

    #region Function

    public void InitializeState(Enemy_State _startState)
    {
        CurrentState = _startState;
        CurrentState.Enter();
    }

    public void ChangeState(Enemy_State _newState)
    {
        CurrentState.Exit();
        CurrentState = _newState;
        CurrentState.Enter();
    }
    #endregion
}
