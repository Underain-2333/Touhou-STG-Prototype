using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_06_MoveState : Enemy_06_State
{
    public Enemy_06_MoveState(Enemy _enemyBase, Enemy_06 _enemy, Enemy_State_Machine _stateMachine, Enemy_Sender[] _enemySenders) : base(_enemyBase, _enemy, _stateMachine, _enemySenders)
    {
    }

    public override void Enter()
    {
        base.Enter();

        StateTimer = 2.5f;
    }

    public override void Update()
    {
        base.Update();

        StateTimer -= Time.deltaTime;

        if (StateTimer < 0)
        {
            Enemy.EnemyStateMachine.ChangeState(Enemy.ShotState);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}
