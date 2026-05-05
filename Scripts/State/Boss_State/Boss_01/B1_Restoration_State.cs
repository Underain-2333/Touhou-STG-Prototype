using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1_Restoration_State : Boss_01_State
{
    public B1_Restoration_State(Boss _bossBase, Boss_01 _boss, Boss_State_Machine _stateMachine, Boss_Sender[] _bossSenders) : base(_bossBase, _boss, _stateMachine, _bossSenders)
    {
    }

    public override void Enter()
    {
        base.Enter();

        Debug.Log("Enter: " + this);

        StateTimer = 5f;

        Boss.fx.PlayUnhitFx(StateTimer);

        Boss.SetSmoothlyMovingInformation(true, Boss.DefaultPosition, 1f);
    }

    public override void Update()
    {
        base.Update();

        StateTimer -= Time.deltaTime;

        if (StateTimer < 0)
        {
            if (Boss_ChangeState_EventBus.Instance != null)
            {
                Boss_ChangeState_EventBus.Instance.NotifyChangeToNextDefaultState();
            }
        }
    }

    public override void Exit()
    {
        base.Exit();

        Boss.SetSmoothlyMovingInformation(false, Boss.DefaultPosition, 0);
    }
}
