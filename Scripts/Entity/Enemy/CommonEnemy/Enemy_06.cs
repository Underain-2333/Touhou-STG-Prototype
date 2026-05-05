using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_06 : Enemy
{
    public Enemy_Sender_06[] EnemySenders;
    public Enemy_06_MoveState MoveState {  get; private set; }
    public Enemy_06_ShotState ShotState { get; private set; }
    public Enemy_06_DeadState DeadState { get; private set; }

    protected override void Awake()
    {
        base.Awake();

        MoveState = new Enemy_06_MoveState(this, this, EnemyStateMachine, null);
        ShotState = new Enemy_06_ShotState(this, this, EnemyStateMachine, EnemySenders);
        DeadState = new Enemy_06_DeadState(this, this, EnemyStateMachine, null);

        this.EnemyStateMachine.InitializeState(MoveState);
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        this.EnemyStateMachine.ChangeState(MoveState);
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
