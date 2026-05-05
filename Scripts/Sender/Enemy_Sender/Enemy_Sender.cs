using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Sender : Sender
{
    public bool canSendBullt;

    //***********按圆形来创建弹幕，区别于SendBullet()***********//
    [SerializeField] private int BulletCountOfCircle;
    [SerializeField] private float RadiusOfBulletsCircle;
    //*******************************************************//

    public override void Awake()
    {
        base.Awake();
    }
    public override void OnEnable()
    {
        base.OnEnable();

        canSendBullt = false;
    }
    public override void Start()
    {
        base.Start();
    }

    public override void Update()
    {
        base.Update();

        if (canSendBullt)
        {
            SendBullet();
        }
    }

    public void SetBoolOfCanSendBullet(bool _bool)
    {
        this.canSendBullt = _bool;
    }

    //***********按圆形来创建弹幕，区别于SendBullet()***********//
    protected void CreateBulletsCircle()
    {
        for (int i = 0; i < BulletCountOfCircle; i++)
        {
            Vector3 _pos = new Vector3(Mathf.Cos(i * (2 * Mathf.PI) / BulletCountOfCircle), Mathf.Sin(i * (2 * Mathf.PI) / BulletCountOfCircle), 0);
            _pos *= RadiusOfBulletsCircle;
            _pos = transform.position + _pos;
            GameObject _newBullet = BulletObjectPool.CreateBullet(Bullet, _pos);
            _newBullet.GetComponent<Bullet>().BulletObjectPool = this.BulletObjectPool;
            Vector3 _dir = transform.position - _pos;
            float _zAngle = Mathf.Atan2(_dir.y, _dir.x) * Mathf.Rad2Deg;
            _newBullet.transform.eulerAngles = new Vector3(0, 0, _zAngle);
        }
    }
    //*******************************************************//

    
}
