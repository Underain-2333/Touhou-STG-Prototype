using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss_01_State : Boss_State
{
    public Boss_01_State(Boss _bossBase, Boss_01 _boss, Boss_State_Machine _stateMachine, Boss_Sender[] _bossSenders) : base(_bossBase, _stateMachine, _bossSenders)
    {
        this.Boss = _boss; 
    }

    protected Boss_01 Boss { get; set; }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();
    }

    public override void Exit()
    {
        base.Exit();
    }

    protected void NotifyBossChangedState(bool _isBossChangedState)
    {
        if (Event_Bus.Instance != null)
        {
            Event_Bus.Instance.NotifyBossChangedState(_isBossChangedState);
        }
    }
}
