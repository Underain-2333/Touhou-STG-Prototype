using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    #region Property
    public bool canMove = true;

    public Bullet_ObjectPool BulletObjectPool;

    public float DefaultLinearVelocity;
    protected float LinearVelocity;

    public float LinearAcceleration;

    public float DefaultAngularVelocity;
    protected float AngularVelocity;

    public float AngularAcceleration;

    public float MaxLinearVelocity;

    public float MinLinearVelocity;

    public float MaxAngularVelocity;

    public float LifeTime;

    private Collider cd {  get; set; }

    private Rigidbody rb {  get; set; }

    protected SpriteRenderer sr;

    protected Color DefaultColor;

    #endregion


    #region Function

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();

        cd = GetComponent<Collider>();

        sr = GetComponentInChildren<SpriteRenderer>();

        DefaultColor = sr.color;
    }

    protected virtual void OnEnable()
    {
        sr.color = DefaultColor;

        LinearVelocity = DefaultLinearVelocity;
        AngularVelocity = DefaultAngularVelocity;
    }

    protected virtual void Start()
    {
        
    }

    protected virtual void Update()
    {
        if (canMove)
        {
            Move();
        }
    }

    public virtual void Move()
    {
        UpdateVelocityOfBullet();

        UpdatePositionOfBullet();
    }

    public void SetBoolOfBulletMove(bool _canMove)
    {
        this.canMove = _canMove;
    }

    public void SetLinearVelocity(float _speed)
    {
        DefaultLinearVelocity = _speed;
        LinearVelocity = _speed;
    }

    #region BulletMovingLogic
    protected void UpdateVelocityOfBullet()
    {
        LinearVelocity = LinearVelocity + LinearAcceleration * Time.deltaTime;
        LinearVelocity = CheckMaxLinearVelocity(LinearVelocity);

        AngularVelocity = AngularVelocity + AngularAcceleration * Time.deltaTime;
        AngularVelocity = CheckMaxAngularVelocity(AngularVelocity);
    }

    protected void UpdatePositionOfBullet()
    {
        transform.Translate(LinearVelocity * Vector2.right * Time.deltaTime, Space.Self);

        transform.rotation *= Quaternion.Euler(new Vector3(0, 0, 1) * AngularVelocity * Time.deltaTime);
    }

    protected float CheckMaxLinearVelocity(float _linearVelcity)
    {
        if (_linearVelcity > MaxLinearVelocity)
        {
            return _linearVelcity = MaxLinearVelocity;
        }
        else if (_linearVelcity < MinLinearVelocity)
        {
            return _linearVelcity = MinLinearVelocity;
        }
        return _linearVelcity;
    }

    protected float CheckMaxAngularVelocity(float _angularVelocity)
    {
        if (_angularVelocity > MaxAngularVelocity)
        {
            return _angularVelocity = MaxAngularVelocity;
        }
        else if (_angularVelocity < -MaxAngularVelocity)
        {
            return _angularVelocity = -MaxAngularVelocity;
        }
        return _angularVelocity;

        
    }
    #endregion

    #endregion

    protected virtual void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Barrier"))
        {
            BulletObjectPool.Destroy(this.gameObject);
        }
    }
}