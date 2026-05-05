using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Sender : Sender
{
    public PlayerSender_ObjectPool PlayerSenderObjectPool;

    public override void Awake()
    {
        base.Awake();
    }

    public override void OnEnable()
    {
        base.OnEnable();

        Event_Bus.OnPlayerChangedState += this.DestroySelf;
    }

    private void OnDisable()
    {
        Event_Bus.OnPlayerChangedState -= this.DestroySelf;
    }

    public override void Start()
    {
        base.Start();
    }

    public override void Update()
    {
        base.Update();
    }

    public virtual void DestroySelf()
    {
        PlayerSenderObjectPool.Destroy(this.gameObject);
    }
}
