using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_08_ShotState : Enemy_08_State
{
    public Enemy_08_ShotState(Enemy _enemyBase, Enemy_08 _enemy, Enemy_State_Machine _stateMachine, Enemy_Sender[] _enemySenders) : base(_enemyBase, _enemy, _stateMachine, _enemySenders)
    {
    }

    public override void Enter()
    {
        base.Enter();

        StateTimer = 3f;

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

        if (StateTimer < 2.5f)//Éä»÷´°¿ÚÎª0.5Ãë
        {
            for (int i = 0; i < EnemySenders.Length; i++)
            {
                EnemySenders[i].SetBoolOfCanSendBullet(false);
            }
        }

        if (StateTimer < 0)
        {
            Enemy.SetEnemyMoveAcceleration(-Enemy.EnemyDefaultMoveAcceleration);

            Enemy.EnemyStateMachine.ChangeState(Enemy.MoveState);
        }
    }

    public override void Exit()
    {
        base.Exit();

        
    }
}
