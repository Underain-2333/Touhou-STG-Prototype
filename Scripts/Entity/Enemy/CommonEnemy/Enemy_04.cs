using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_04 : Enemy
{
    public Enemy_Sender_04[] EnemySenders;
    public Enemy_04_MoveState MoveState {  get; set; }
    public Enemy_04_ShotState ShotState { get; set; }
    public Enemy_04_DeadState DeadState { get; set; }

    protected override void Awake()
    {
        base.Awake();

        MoveState = new Enemy_04_MoveState(this, this, EnemyStateMachine, null);
        ShotState = new Enemy_04_ShotState(this, this, EnemyStateMachine, EnemySenders);
        DeadState = new Enemy_04_DeadState(this, this, EnemyStateMachine, null);

        EnemyStateMachine.InitializeState(MoveState);
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        EnemyStateMachine.ChangeState(MoveState);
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

        PlayAudio(AudioClips[0], 1, 0, 1);

        EnemyStateMachine.ChangeState(DeadState);
    }

    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);
    }
}
