using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_State_Machine 
{
    public Player_State CurrentState { get; private set; }

    #region Function

    public void InitializeState(Player_State _startState)
    {
        CurrentState = _startState;
        CurrentState.Enter();
    }

    public void ChangeState(Player_State _newState)
    {
        CurrentState.Exit();
        CurrentState = _newState;
        CurrentState.Enter();
    }
    #endregion

}
