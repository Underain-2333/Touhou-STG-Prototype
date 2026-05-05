using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_03_TempState : Enemy_03_State
{
    //***********这个状态用于是一个过度状态，用于解决敌人被创建时无法发射子弹的问题***********//
    public Enemy_03_TempState(Enemy _enemyBase, Enemy_03 _enemy, Enemy_State_Machine _stateMachine, Enemy_Sender[] _enemySenders) : base(_enemyBase, _enemy, _stateMachine, _enemySenders)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();

        Enemy.EnemyStateMachine.ChangeState(Enemy.ShotState);
    }

    public override void Exit()
    {
        base.Exit();
    }
}
