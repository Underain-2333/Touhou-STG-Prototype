using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_02_State : Enemy_State
{
    public Enemy_02_State(Enemy _enemyBase, Enemy_02 _enemy,Enemy_State_Machine _stateMachine, Enemy_Sender[] _enemySenders) : base(_enemyBase, _stateMachine, _enemySenders)
    {
        this.Enemy = _enemy;
    }

    protected Enemy_02 Enemy {  get; set; }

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
