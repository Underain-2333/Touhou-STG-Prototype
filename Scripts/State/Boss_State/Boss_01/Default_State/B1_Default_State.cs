using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1_Default_State : Boss_01_State
{
    public B1_Default_State(Boss _bossBase, Boss_01 _boss, Boss_State_Machine _stateMachine, Boss_Sender[] _bossSenders) : base(_bossBase, _boss, _stateMachine, _bossSenders)
    {
    }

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

        for (int i = 0; i < BossSenders.Length; i++)
        {
            BossSenders[i].SetBoolOfCanSendBullet(false);
        }

        NotifyBossChangedState(true);

        Boss.SetActiveOfSenders(BossSenders, false);

    }

    protected void NotifyToChangeState()
    {
        if (Boss_ChangeState_EventBus.Instance != null)
        {
            Boss_ChangeState_EventBus.Instance.NotifyChangeToNextSpellCardState();
        }
    }
}
