using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1_DefaultSender_03 : Boss_Sender
{
    [SerializeField] private Transform Player;

    private Vector3 Direction;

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
            CheckPositionOfPlayer();
            this.SetRotation(transform.eulerAngles.z + 90);
            SendBullet();
        }
    }

    private void CheckPositionOfPlayer()
    {
        Direction = Player.position - transform.parent.position;

        transform.rotation = Quaternion.LookRotation(Vector3.forward, Direction);
    }
}
