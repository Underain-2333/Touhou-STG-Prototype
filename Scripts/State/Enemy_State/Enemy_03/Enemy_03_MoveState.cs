using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_03_MoveState : Enemy_03_State
{
    public Enemy_03_MoveState(Enemy _enemyBase, Enemy_03 _enemy, Enemy_State_Machine _stateMachine, Enemy_Sender[] _enemySenders) : base(_enemyBase, _enemy, _stateMachine, _enemySenders)
    {
    }
    public override void Enter()
    {
        base.Enter();

        StateTimer = 1;
    }

    public override void Update()
    {
        base.Update();

        StateTimer -= Time.deltaTime;

        if (StateTimer < 0)
        {
            Enemy.Move(Enemy.MoveSpeed);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}
