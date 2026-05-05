using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Bullet_Laser : Enemy_Bullet
{
    private float MoveTime;

    public float TempLinearAcceleration;//应当设置此值
    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        LinearAcceleration = TempLinearAcceleration;
        MoveTime = 1.5f;
        canMove = true;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
    }

    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        base.Update();

        MoveTime -= Time.deltaTime;

        if (LinearVelocity == 0)
        {
            canMove = false;
        }

        if (MoveTime < 0 && !canMove)
        {
            canMove = true;
            LinearAcceleration = -LinearAcceleration;
        }
    }

    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);
    }
}
