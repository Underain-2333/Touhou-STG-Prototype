using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Item : MonoBehaviour
{
    #region Property

    public Item_ObjectPool ItemObjectPool;

    protected Transform PlayerTransform;

    protected Collider cd;

    protected Rigidbody rb;

    public float LinearVelocity;

    public float LinearAcceleration;

    public float MaxLinearVelocity;

    public float MinLinearVelocity;

    protected float CurrentVelocity;

    protected bool isMovingToPlayer = false;

    //***********以下三个字段用于解决Item在Player已经在收点区域时，直接被收走的Bug***********//
    protected bool isKnocked = true;
    protected float KnockTime = 0.6f;
    protected float Timer;
    //*********************************************************************************//

    protected Vector3 Input;



    #endregion

    #region Function

    protected virtual void Awake()
    {
        cd = GetComponent<Collider>();  
        rb = GetComponent<Rigidbody>();
    }

    protected virtual void OnEnable()
    {
        Timer = KnockTime;
        isMovingToPlayer = false;
        isKnocked = true;
        CurrentVelocity = LinearVelocity;

        Event_Bus.OnPlayerEnterArea += this.CheckPlayerInArea;
    }

    protected virtual void OnDisable()
    {
        Event_Bus.OnPlayerEnterArea -= this.CheckPlayerInArea;
    }

    protected virtual void Start()
    {
        
    }

    protected virtual void Update()
    {
        //***********避免Item在Player已经在收点区域时，直接被收走，而是先“播放”一段Item生成的动画才被收走***********//
        Timer -= Time.deltaTime;
        if (Timer < 0  && isKnocked)
        {
            isKnocked = false;
        }
        //***************************************************************************************************//

        if (isMovingToPlayer && !isKnocked)
        {
            Input = PlayerTransform.position - transform.position;
            Input = Input.normalized;

            transform.position += Input * 20 * Time.deltaTime;

            return;
        }

        UpdateVelocityOfItem();

        UpdatePositionOfItem();
    }


    //**************Item移动逻辑**************//
    protected void UpdatePositionOfItem()
    {
        transform.Translate(CurrentVelocity * Vector2.up * Time.deltaTime, Space.Self);
    }

    protected void UpdateVelocityOfItem()
    {
        CurrentVelocity = CurrentVelocity + LinearAcceleration * Time.deltaTime;
        CurrentVelocity = CheckMaxLinearVelocity(CurrentVelocity);
    }

    protected float CheckMaxLinearVelocity(float _linearVelocity)
    {
        if (_linearVelocity > MaxLinearVelocity)
        {
            return _linearVelocity = MaxLinearVelocity;
        }
        if (_linearVelocity < MinLinearVelocity)
        {
            return _linearVelocity = MinLinearVelocity;
        }
        return _linearVelocity;

    }

    //*************************************//

    protected void CheckPlayerInArea(PlayerEnterAreaEventArgs _eventArgs)
    {
        isMovingToPlayer = _eventArgs.isPlayerInArea;

        PlayerTransform = _eventArgs.PlayerTransform;
    }

    #endregion

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Barrier") || other.CompareTag("Player"))
        {
            ItemObjectPool.Destroy(this.gameObject);
        }
    }
}
