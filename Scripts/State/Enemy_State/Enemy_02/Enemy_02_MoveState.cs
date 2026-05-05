using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_02_MoveState : Enemy_02_State
{
    public Enemy_02_MoveState(Enemy _enemyBase, Enemy_02 _enemy, Enemy_State_Machine _stateMachine, Enemy_Sender[] _enemySenders) : base(_enemyBase, _enemy, _stateMachine, _enemySenders)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();

        Enemy.Move(Enemy.MoveSpeed);

        if (Enemy.MoveSpeed == 0)
        {
            Enemy.EnemyStateMachine.ChangeState(Enemy.ShotState);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}
