using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_03_ShotState : Enemy_03_State
{
    public Enemy_03_ShotState(Enemy _enemyBase, Enemy_03 _enemy, Enemy_State_Machine _stateMachine, Enemy_Sender[] _enemySenders) : base(_enemyBase, _enemy, _stateMachine, _enemySenders)
    {
    }

    public override void Enter()
    {
        base.Enter();

        StateTimer = 8;

        Enemy.PlayAudio(Enemy.AudioClips[0], 1, 0, 1);

        for (int i = 0; i < EnemySenders.Length; i++)
        {
            EnemySenders[i].SetBoolOfCanSendBullet(true);
        }
    }

    public override void Update()
    {
        base.Update();

        StateTimer -= Time.deltaTime;


        if (Enemy.MoveSpeed > 0)
        {
            Enemy.Move(Enemy.MoveSpeed);
        }

        if (StateTimer < 0)
        {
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
