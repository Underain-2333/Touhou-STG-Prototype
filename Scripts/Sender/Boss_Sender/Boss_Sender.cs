using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss_Sender : Enemy_Sender
{
    public override void Awake()
    {
        base.Awake();
    }

    public override void OnEnable()
    {
        base.OnEnable();
    }

    public override void Start()
    {
        base.Start();
    }

    public override void Update()
    {
        base.Update();
    }

    public void SetSenderActive(bool _bool)
    {
        this.gameObject.SetActive(_bool);
    }
}
