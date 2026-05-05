using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1_SpellCard_State : Boss_01_State
{
    public B1_SpellCard_State(Boss _bossBase, Boss_01 _boss, Boss_State_Machine _stateMachine, Boss_Sender[] _bossSenders) : base(_bossBase, _boss, _stateMachine, _bossSenders)
    {
    }

    public override void Enter()
    {
        base.Enter();

        Boss.SymmetryFactor = 1;
    }

    public override void Update()
    {
        base.Update();

        StateTimer -= Time.deltaTime;

        if (StateTimer < 0)
        {
            //播报：Spell Card Bonus Failed
            NotifySpellCardBroke(false, StateTimer);

            Boss.BossStateMachine.ChangeState(Boss.IdleState);
        }
        if (Boss.CurrentHP == 0)
        {
            //播报：Spell Card Bonus!
            NotifySpellCardBroke(true, StateTimer);

            Boss.PlayAudio(Boss.AudioClips[4], 1, 0, 1);

            Boss.BossStateMachine.ChangeState(Boss.RestorationState);
        }
    }

    public override void Exit()
    {
        base.Exit();

        for (int i = 0; i < BossSenders.Length; i++)
        {
            BossSenders[i].SetBoolOfCanSendBullet(false);
        }
        NotifyBossChangedState(true);

        NotifyBossSpellCardEnd(true);

        Boss.SetActiveOfSenders(BossSenders, false);
    }

    protected void NotifySpellCardBroke(bool _bool, float _remainingTime)
    {
        if (Event_Bus.Instance != null)
        {
            Event_Bus.Instance.NotifyBossSpellCardBroke(_bool, _remainingTime);
        }
    }

    protected void NotifyBossSpellCardEnd(bool _bool)
    {
        if (Event_Bus.Instance != null)
        {
            Event_Bus.Instance.NotifyBossSpellCardEnd(_bool);
        }
    }

    protected void NotifyToChangeState()
    {
        if (Boss_ChangeState_EventBus.Instance != null) 
        {
            Boss_ChangeState_EventBus.Instance.NotifyChangeToNextDefaultState();
        }
    }//可能使用的方法，先放着不使用
}
