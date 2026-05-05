using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1_SpellCardSender_01 : B1_Sender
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
        if (canSendBullt)
        {
            if (Event_Bus.Instance != null)
            {
                CreateBulletsCircle();  
                Event_Bus.Instance.NotifyBossBulletMove(false);
            }
        }
    }
}
