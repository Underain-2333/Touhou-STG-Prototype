using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Sender_07 : Enemy_Sender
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
        this.SetRotation(transform.parent.eulerAngles.z + 90);//вт╩З╬я

        base.Update();
    }
}
