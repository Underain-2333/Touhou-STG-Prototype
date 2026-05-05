using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1_Dead_State : Boss_01_State
{
    public B1_Dead_State(Boss _bossBase, Boss_01 _boss, Boss_State_Machine _stateMachine, Boss_Sender[] _bossSenders) : base(_bossBase, _boss, _stateMachine, _bossSenders)
    {
    }

    public override void Enter()
    {
        base.Enter();

        StateTimer = 3f;

        Boss.PlayAudio(Boss.AudioClips[7], 1, 0, 1);

        Boss.fx.PlayUnhitFx(StateTimer);
    }

    public override void Update()
    {
        base.Update();

        StateTimer -= Time.deltaTime;

        if (StateTimer < 0 && !Boss.isDead)
        {
            if (Event_Bus.Instance != null)
            {
                Event_Bus.Instance.NotifyStageClear(true);
            }

            Boss.isDead = true;
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}
