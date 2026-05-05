using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Bullet : Bullet
{
    [SerializeField] private bool canBeDestrotyedByBomb;
    private bool isPlayerInBombState;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        isPlayerInBombState = false;

        if (canBeDestrotyedByBomb)
        {
            Event_Bus.OnPlayerInBombState += this.CheckPlayerInBombState;
        }
    }

    protected virtual void OnDisable()
    {
        Event_Bus.OnPlayerInBombState -= this.CheckPlayerInBombState;
    }

    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        base.Update();

        if (isPlayerInBombState)//·ÅBÏûµ¯
        {
            BulletObjectPool.Destroy(this.gameObject);
        }
    }

    public override void Move()
    {
        base.Move();
    }

    private void CheckPlayerInBombState(bool _bool)
    {
        isPlayerInBombState = _bool;
    }

    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);
    }
}
