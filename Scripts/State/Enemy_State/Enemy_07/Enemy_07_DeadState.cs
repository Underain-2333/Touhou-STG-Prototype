using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_07_DeadState : Enemy_07_State
{
    public Enemy_07_DeadState(Enemy _enemyBase, Enemy_07 _enemy, Enemy_State_Machine _stateMachine, Enemy_Sender[] _enemySenders) : base(_enemyBase, _enemy, _stateMachine, _enemySenders)
    {
    }

    public override void Enter()
    {
        base.Enter();

        Enemy.EnemyObjectPool.Destroy(Enemy.gameObject);
    }

    public override void Update()
    {
        base.Update();
    }

    public override void Exit()
    {
        base.Exit();
    }
}
