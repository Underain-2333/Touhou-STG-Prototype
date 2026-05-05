using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1_Default_State_01 : B1_Default_State
{
    private Coroutine DefaultAttack_01_Coroutine;//用于存储协程变量

    public B1_Default_State_01(Boss _bossBase, Boss_01 _boss, Boss_State_Machine _stateMachine, Boss_Sender[] _bossSenders) : base(_bossBase, _boss, _stateMachine, _bossSenders)
    {
    }

    public override void Enter()
    {
        base.Enter();

        Debug.Log("Enter: " + this);//测试

        StateTimer = 15f;

        Boss.SetRestoringHPInformation(true, 200);

        Boss.SetActiveOfSenders(BossSenders, true);

        DefaultAttack_01_Coroutine = Boss.StartCoroutine(Boss.DefaultAttack_01());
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

        Boss.SetSmoothlyMovingInformation(false, new Vector3(0,0,0), 0);

        Boss.StopCoroutine(DefaultAttack_01_Coroutine);
    }
}
