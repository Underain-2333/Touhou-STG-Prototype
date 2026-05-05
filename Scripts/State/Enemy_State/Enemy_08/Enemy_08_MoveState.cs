using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_08_MoveState : Enemy_08_State
{
    public Enemy_08_MoveState(Enemy _enemyBase, Enemy_08 _enemy, Enemy_State_Machine _stateMachine, Enemy_Sender[] _enemySenders) : base(_enemyBase, _enemy, _stateMachine, _enemySenders)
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
