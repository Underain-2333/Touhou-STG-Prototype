using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss_Bullet : Enemy_Bullet
{
    private bool isBossChangedState;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        isBossChangedState = false;

        Event_Bus.OnBossChangedState += this.CheckBossChangedState;
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        Event_Bus.OnBossChangedState -= this.CheckBossChangedState;
    }

    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        base.Update();

        if (isBossChangedState)//Boss转换阶段消除所有弹幕
        {
            BulletObjectPool.Destroy(this.gameObject);
        }
    }

    private void CheckBossChangedState(bool _bool)
    {
        isBossChangedState = _bool;
    }

    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);
    }
}
