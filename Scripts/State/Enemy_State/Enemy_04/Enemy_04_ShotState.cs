using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_04_ShotState : Enemy_04_State
{
    public Enemy_04_ShotState(Enemy _enemyBase, Enemy_04 _enemy, Enemy_State_Machine _stateMachine, Enemy_Sender[] _enemySenders) : base(_enemyBase, _enemy, _stateMachine, _enemySenders)
    {
    }

    public override void Enter()
    {
        base.Enter();

        for (int i = 0; i < EnemySenders.Length; i++)
        {
            EnemySenders[i].SetBoolOfCanSendBullet(true);
        }
    }

    public override void Update()
    {
        base.Update();

        Enemy.EnemyStateMachine.ChangeState(Enemy.MoveState);
    }

    public override void Exit()
    {
        base.Exit();

        Enemy.MoveSpeed = Enemy.EnemyDefaultMoveSpeed;

        for (int i = 0; i < EnemySenders.Length; i++)
        {
            EnemySenders[i].SetBoolOfCanSendBullet(false);
        }
    }
}
