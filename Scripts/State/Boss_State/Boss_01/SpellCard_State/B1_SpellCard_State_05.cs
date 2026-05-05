using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1_SpellCard_State_05 : B1_SpellCard_State
{
    private Coroutine SpellCardAttack_05_Coroutine;
    public B1_SpellCard_State_05(Boss _bossBase, Boss_01 _boss, Boss_State_Machine _stateMachine, Boss_Sender[] _bossSenders) : base(_bossBase, _boss, _stateMachine, _bossSenders)
    {
    }

    public override void Enter()
    {
        base.Enter();

        Debug.Log("Enter: " + this);//≤‚ ‘

        StateTimer = 60f;

        Boss.PlayAudio(Boss.AudioClips[0], 1, 0, 1);

        Boss.NotifySpellCardAttack(true, "SpellCard-[05]", StateTimer);

        Boss.SetRestoringHPInformation(true, 500);

        Boss.SetActiveOfSenders(BossSenders, true);

        SpellCardAttack_05_Coroutine = Boss.StartCoroutine(Boss.SpellCardAttack_05());
    }

    public override void Update()
    {
        //÷’∑˚

        StateTimer -= Time.deltaTime;

        if (StateTimer < 0)
        {
            //≤•±®£∫Spell Card Bonus Failed
            NotifySpellCardBroke(false, StateTimer);

            Boss.BossStateMachine.ChangeState(Boss.DeadState);
        }
        if (Boss.CurrentHP == 0)
        {
            //≤•±®£∫Spell Card Bonus!
            NotifySpellCardBroke(true, StateTimer);

            Boss.PlayAudio(Boss.AudioClips[4], 1, 0, 1);

            Boss.BossStateMachine.ChangeState(Boss.DeadState);
        }
    }

    public override void Exit()
    {
        base.Exit();

        Boss.SC_05_WarningArea.SetActive(false);

        Boss.SetSmoothlyMovingInformation(false, new Vector3(0, 0, 0), 0);

        Boss.StopCoroutine(SpellCardAttack_05_Coroutine);

        
    }
}
