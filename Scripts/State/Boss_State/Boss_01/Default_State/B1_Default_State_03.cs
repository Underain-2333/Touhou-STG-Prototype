using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1_Default_State_03 : B1_Default_State
{
    private Coroutine DefaultAttack_03_Coroutine;

    public B1_Default_State_03(Boss _bossBase, Boss_01 _boss, Boss_State_Machine _stateMachine, Boss_Sender[] _bossSenders) : base(_bossBase, _boss, _stateMachine, _bossSenders)
    {
    }

    public override void Enter()
    {
        base.Enter();

        Debug.Log("Enter: " + this);//≤‚ ‘

        StateTimer = 45f;

        Boss.SetRestoringHPInformation(true, 300);

        Boss.SetActiveOfSenders(BossSenders, true);

        DefaultAttack_03_Coroutine = Boss.StartCoroutine(Boss.DefaultAttack_03());
    }

    public override void Update()
    {
        base.Update();

        StateTimer -= Time.deltaTime;  

        if (StateTimer < 0 || Boss.CurrentHP == 0)
        {
            NotifyToChangeState();
        }
    }

    public override void Exit()
    {
        base.Exit();

        Boss.SetSmoothlyMovingInformation(false, new Vector3(0, 0, 0), 0);

        Boss.StopCoroutine(DefaultAttack_03_Coroutine);
    }
}
