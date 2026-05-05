using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LowSpeedState_Sender : Player_Sender
{
    public override void Awake()
    {
        base.Awake();
    }

    public override void Start()
    {
        base.Start();
    }

    public override void Update()
    {
        base.Update();

        if (Input.GetKey(KeyCode.Z))
        {
            SendBullet();

        }
    }
}
