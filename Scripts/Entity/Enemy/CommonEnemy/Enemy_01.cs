using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_01 : Enemy
{
    public Enemy_Sender_01[] EnemySenders;
    public Enemy_01_Default_State DefaultState {  get; private set; }
    public Enemy_01_Shot_State ShotState { get; private set; }
    public Enemy_01_Dead_State DeadState { get; private set; }


    protected override void Awake()
    {
        base.Awake();

        DefaultState = new Enemy_01_Default_State(this, this,EnemyStateMachine, null);
        ShotState = new Enemy_01_Shot_State(this, this, EnemyStateMachine, EnemySenders);
        DeadState = new Enemy_01_Dead_State(this, this, EnemyStateMachine, null);

        this.EnemyStateMachine.InitializeState(DefaultState);
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        this.EnemyStateMachine.ChangeState(DefaultState);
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

        transform.position += input * _moveSpeed* Time.deltaTime;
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
