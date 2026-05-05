using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1_SpellCard_State_01 : B1_SpellCard_State
{
    private Coroutine SpellCardAttack_01_Coroutine;
    public B1_SpellCard_State_01(Boss _bossBase, Boss_01 _boss, Boss_State_Machine _stateMachine, Boss_Sender[] _bossSenders) : base(_bossBase, _boss, _stateMachine, _bossSenders)
    {
    }

    public override void Enter()
    {
        base.Enter();

        Debug.Log("Enter: " + this);//≤‚ ‘

        StateTimer = 60f;

        Boss.PlayAudio(Boss.AudioClips[0], 1, 0, 1);

        Boss.NotifySpellCardAttack(true, "SpellCard-[01]", StateTimer);

        Boss.SetRestoringHPInformation(true, 500);

        Boss.SetActiveOfSenders(BossSenders, true);

        SpellCardAttack_01_Coroutine = Boss.StartCoroutine(Boss.SpellCardAttack_01());
    }

    public override void Update()
    {
        base.Update();
    }

    public override void Exit()
    {
        base.Exit();

        Boss.SetSmoothlyMovingInformation(false, new Vector3(0, 0, 0), 0);

        Boss.StopCoroutine(SpellCardAttack_01_Coroutine);
    }

    
}
