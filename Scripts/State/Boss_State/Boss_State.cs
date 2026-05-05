using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss_State 
{
    public Boss_State(Boss _bossBase, Boss_State_Machine _stateMachine, Boss_Sender[] _bossSenders)
    {
        this.BossBase = _bossBase;
        this.BossStateMachine = _stateMachine;
        this.BossSenders = _bossSenders;
    } //¹¹ÔìÆ÷
    #region Property
    protected Boss BossBase { get; private set; }
    protected Boss_State_Machine BossStateMachine { get; private set; }
    protected Boss_Sender[] BossSenders { get; private set; }

    protected float StateTimer;

    #endregion

    #region Function

    public virtual void Enter()
    {

    }

    public virtual void Update()
    {

    }

    public virtual void Exit()
    {

    }

    #endregion
}
