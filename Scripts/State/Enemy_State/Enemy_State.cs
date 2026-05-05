using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_State 
{
    public Enemy_State(Enemy _enemyBase, Enemy_State_Machine _stateMachine, Enemy_Sender[] _enemySenders)
    {
        this.EnemyBase = _enemyBase;
        this.EnemyStateMachine = _stateMachine;
        this.EnemySenders = _enemySenders;
    }//¹¹ÔìÆ÷

    #region Property
    protected Enemy EnemyBase {  get; private set; }
    protected Enemy_State_Machine EnemyStateMachine {  get; private set; }
    protected Enemy_Sender[] EnemySenders {  get; private set; }

    protected float StateTimer;

    #endregion


    #region Function

    public virtual void Enter()
    {

    }

    public virtual void Update()
    {

    }

    public virtual void Exit() 
    {
        
    }    

    #endregion
}
