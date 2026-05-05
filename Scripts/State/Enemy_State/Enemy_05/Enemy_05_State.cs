using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_05_State : Enemy_State
{
    public Enemy_05_State(Enemy _enemyBase, Enemy_05 _enemy,Enemy_State_Machine _stateMachine, Enemy_Sender[] _enemySenders) : base(_enemyBase, _stateMachine, _enemySenders)
    {
        this.Enemy = _enemy;
    }
    protected Enemy_05 Enemy { get; set; }

    public override void Enter()
    {
        base.Enter();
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
