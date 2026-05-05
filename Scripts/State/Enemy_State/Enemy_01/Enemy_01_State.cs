using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_01_State : Enemy_State
{
    public Enemy_01_State(Enemy _enemyBase, Enemy_01 _enemy, Enemy_State_Machine _stateMachine, Enemy_Sender[] _enemySenders) : base(_enemyBase, _stateMachine, _enemySenders)
    {
        this.Enemy = _enemy;
    }

    protected Enemy_01 Enemy {  get; set; }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();

        Enemy.Move(Enemy.MoveSpeed);
    }

    public override void Exit()
    {
        base.Exit();
    }
}
