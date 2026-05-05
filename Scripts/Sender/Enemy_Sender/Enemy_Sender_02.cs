using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Sender_02 : Enemy_Sender
{
    private bool isKnocked;//锁定Player *以后创建自机狙时都可以参照此类的思路* //

    public override void Awake()
    {
        base.Awake();
    }

    public override void OnEnable()
    {
        base.OnEnable();

        isKnocked = false;
    }

    public override void Start()
    {
        base.Start();
    }

    public override void Update()
    {
        if (!isKnocked && canSendBullt)
        {
            isKnocked = true;
            this.SetRotation(transform.parent.eulerAngles.z + 90);//自机狙
        }
        base.Update();
    }
}
