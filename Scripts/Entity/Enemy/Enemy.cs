using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Enemy : Entity
{
    #region Property

    public Enemy_State_Machine EnemyStateMachine {  get; private set; }

    public Enemy_ObjectPool EnemyObjectPool;

    public int Score;

    public float EnemyDefaultMoveSpeed;
    public float EnemyDefaultMaxMoveSpeed;
    public float EnemyDefaultMinMoveSpeed;
    public float EnemyDefaultMoveAcceleration;

    public float EnemyMaxMoveSpeed;

    public float EnemyMinMoveSpeed;

    public float EnemyMoveAcceleration;

    [SerializeField] protected Transform Player;

    public bool canKnowPositionOfPlayer;
    #endregion

    #region Function

    protected override void Awake()
    {
        base.Awake();

        EnemyStateMachine = new Enemy_State_Machine();
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        MoveSpeed = EnemyDefaultMoveSpeed;
        EnemyMaxMoveSpeed = EnemyDefaultMaxMoveSpeed;
        EnemyMinMoveSpeed = EnemyDefaultMinMoveSpeed;
        EnemyMoveAcceleration = EnemyDefaultMoveAcceleration;

    }

    protected override void Update()
    {
        base.Update();

        UpdateMoveSpeedOfEnemy();

        if (canKnowPositionOfPlayer)
        {
            Player = GameObject.FindGameObjectWithTag("Player").transform;
            UpdateForwardToPlayer();
        }//自机狙逻辑
    }

    public void SetEnemyMoveAcceleration(float _acceleration)
    {
        this.EnemyMoveAcceleration = _acceleration;
    }
    public override void Move(float _moveSpeed)
    {
        base.Move(_moveSpeed);
    }
    public virtual void SetEnemyInput(Vector3 _input)
    {
        this.input = _input;
    }//便于在创建Enemy时设置其input


    protected virtual void Die(int _score)
    {   
        CreateItem();

        if (Event_Bus.Instance != null)
        {
            GetInformationEventArgs _eventArgs = new GetInformationEventArgs();

            _eventArgs.Name = "Enemy";

            _eventArgs.Value = _score;

            Event_Bus.Instance.NotifyEnemyDead(_eventArgs);
        }//通知全局：Enemy已死亡！！  
    }
    protected virtual void UpdateForwardToPlayer()//敌人朝向玩家逻辑
    {
        Vector3 direction = Player.position - transform.position;

        transform.rotation = Quaternion.LookRotation(Vector3.forward, direction);
    }
    protected void UpdateMoveSpeedOfEnemy()
    {
        MoveSpeed = MoveSpeed + EnemyMoveAcceleration * Time.deltaTime;
        MoveSpeed = CheckEnemyMaxMoveSpeed(MoveSpeed);
    }
    private float CheckEnemyMaxMoveSpeed(float _enemyMoveSpeed)
    {
        if (_enemyMoveSpeed > EnemyMaxMoveSpeed)
        {
            return _enemyMoveSpeed = EnemyMaxMoveSpeed; 
        }
        if (_enemyMoveSpeed < EnemyMinMoveSpeed)
        {
            return _enemyMoveSpeed = EnemyMinMoveSpeed;
        }
        return _enemyMoveSpeed;
    }


    #endregion

    protected virtual void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Barrier") && this.name != "Boss_01")
        {
            EnemyObjectPool.Destroy(this.gameObject);
        }
    }
}
