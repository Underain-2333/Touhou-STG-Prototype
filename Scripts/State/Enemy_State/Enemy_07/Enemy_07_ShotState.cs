using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_07_ShotState : Enemy_07_State
{
    public Enemy_07_ShotState(Enemy _enemyBase, Enemy_07 _enemy, Enemy_State_Machine _stateMachine, Enemy_Sender[] _enemySenders) : base(_enemyBase, _enemy, _stateMachine, _enemySenders)
    {
    }

    public override void Enter()
    {
        base.Enter();

        StateTimer = 10f;

        for (int i = 0; i < EnemySenders.Length; i++)
        {
            EnemySenders[i].SetBoolOfCanSendBullet(true);
        }
    }

    public override void Update()
    {
        base.Update();

        StateTimer -= Time.deltaTime;

        if (StateTimer < 0)
        {
            Enemy.EnemyMinMoveSpeed = -1f;

            Enemy.EnemyStateMachine.ChangeState(Enemy.MoveState);
        }
    }

    public override void Exit()
    {
        base.Exit();

        for (int i = 0; i < EnemySenders.Length; i++)
        {
            EnemySenders[i].SetBoolOfCanSendBullet(false);
        }
    }
}
