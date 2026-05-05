using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss : Enemy
{
    public bool isDead = false;

    public Boss_State_Machine BossStateMachine { get; private set; }

    protected override void Awake()
    {
        base.Awake();

        BossStateMachine = new Boss_State_Machine();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
    }

    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        base.Update();
    }

}
