using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_03 : Enemy
{
    public Enemy_Sender_03[] EnemySenders;
    public Enemy_03_TempState TempState {  get; set; }
    public Enemy_03_MoveState MoveState {  get; set; }
    public Enemy_03_ShotState ShotState { get; set; }
    public Enemy_03_DeadState DeadState { get; set; }


    protected override void Awake()
    {
        base.Awake();

        TempState = new Enemy_03_TempState(this, this, EnemyStateMachine, null);
        MoveState = new Enemy_03_MoveState(this, this, EnemyStateMachine, null);
        ShotState = new Enemy_03_ShotState(this, this, EnemyStateMachine, EnemySenders);
        DeadState = new Enemy_03_DeadState(this, this, EnemyStateMachine, null);

        EnemyStateMachine.InitializeState(TempState);
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        EnemyStateMachine.ChangeState(TempState);
    }

    protected override void Start()
    { 
        base.Start();
       
    }

    protected override void Update()
    {
        base.Update();

        EnemyStateMachine.CurrentState.Update();

        if (CurrentHP < 0)
        {
            Die(this.Score);
        }
    }

    public override void Move(float _moveSpeed)
    {
        base.Move(_moveSpeed);

        transform.position += input * _moveSpeed * Time.deltaTime;
    }

    protected override void Die(int _score)
    {
        base.Die(_score);

        PlayAudio(AudioClips[1], 1, 0, 1);

        EnemyStateMachine.ChangeState(DeadState);
    }

    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);
    }
}
