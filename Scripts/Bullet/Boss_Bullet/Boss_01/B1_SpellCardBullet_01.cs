using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1_SpellCardBullet_01 : Boss_Bullet
{
    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        Event_Bus.OnBossBulletMove += SetBoolOfBulletMove;
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        Event_Bus.OnBossBulletMove -= SetBoolOfBulletMove;
    }

    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        base.Update();
    }

    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);
    }
}
