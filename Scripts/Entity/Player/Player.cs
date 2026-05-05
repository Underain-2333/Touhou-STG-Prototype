using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Player : Entity
{
    #region Property

    public bool isPaused = false;

    private bool isFullLevel = false;//控制通知FullPowerModeUI

    //****************用于动态控制Sender的数量****************//
    public Player_SenderController PlayerSenderController;

    public int NumberOfSender;

    public int NumberOfShottingLine;

    public float DistanceBetweenSenders;
    //*****************************************************//

    public GameObject HitBox;

    //*******以下两个字段用于获取CheckGrazeCollider子物体的碰撞箱，用于修复在复活状态下仍然可以擦弹的Bug*******//
    private CheckGrazeCollider CheckGrazeCollider;
    public Collider GrazeCollider;
    //**************************************************************************************************//

    public float LowMoveSpeed;

    public Default_Sender DefaultSender;
    public LowSpeedState_Sender LowSpeedStateSender;
    public BombState_Sender BombStateSender;

    public Default_State DefaultState { get; private set; }
    public LowSpeed_State LowSpeedState { get; private set; }
    public Bomb_State BombState {  get; private set; }
    public Dead_State DeadState { get; private set; }
    public TrueDead_State TrueDeadState { get; private set; }
    public Restoration_State RestorationState { get; private set; }
    public Player_State_Machine PlayerStateMachine { get; private set; }

    public float CdActiveTime;//用于解决复活后没有无敌帧的问题

    public int CurrentBomb;

    public int MaxBomb;

    public int CurrentLevel;

    public int MaxLevel;

    private int TempLevel;

    private bool isInBombState = false;//解决放B状态下升级就直接被踢回默认状态的Bug

    #endregion

    #region Function

    protected override void Awake()
    {
        base.Awake();

        Time.timeScale = 1f;

        PlayerStateMachine = new Player_State_Machine();
        DefaultState = new Default_State(this, PlayerStateMachine, DefaultSender);
        LowSpeedState = new LowSpeed_State(this, PlayerStateMachine, LowSpeedStateSender);
        BombState = new Bomb_State(this, PlayerStateMachine, BombStateSender);
        DeadState = new Dead_State(this, PlayerStateMachine, null);
        TrueDeadState = new TrueDead_State(this, PlayerStateMachine, null);
        RestorationState = new Restoration_State(this, PlayerStateMachine, null);
        
    }

    protected override void Start()
    {
        base.Start();

        CurrentHP = 3;

        CurrentBomb = 3;

        CurrentLevel = 0;

        TempLevel = -1;

        SetDefaultPosition(DefaultPosition);

        PlayerStateMachine.InitializeState(DefaultState);

        //*************获取擦弹检测上的碰撞箱*************//
        CheckGrazeCollider = GetComponentInChildren<CheckGrazeCollider>();
        GrazeCollider = CheckGrazeCollider.GetComponent<Collider>();
        //*********************************************//

        Event_Bus.OnGamePaused += SetBoolOfIsPaused;
        Event_Bus.OnPlayerInBombState += this.CheckBombState;
    }

    private void OnDisable()
    {
        Event_Bus.OnGamePaused -= SetBoolOfIsPaused;
        
        Event_Bus.OnPlayerInBombState -= this.CheckBombState;
    }

    protected override void Update()
    {
        base.Update();

        CheckInput();

        CheckMaxHP();

        CheckMaxBomb();

        CheckLevel();

        PlayerStateMachine.CurrentState.Update();

        if (this.CurrentLevel == MaxLevel && !isFullLevel)
        {
            if (Event_Bus.Instance != null)
            {
                Event_Bus.Instance.NotifyPlayerFullLevel(true);
            }
            isFullLevel = true;
        }//通知FullPowerModeUI

        RestrictSelfPositon();

    }

    public override void Move(float _moveSpeed)
    {
        base.Move(_moveSpeed);

        transform.position += input * _moveSpeed * Time.deltaTime;

    }

    private void SetBoolOfIsPaused(bool _bool)
    {
        isPaused = _bool;
    }

    private void CheckInput()
    {
        input = new Vector3(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"), 0);
        input = input.normalized;
    }

    private void CheckMaxHP()
    {
        if (CurrentHP > MaxHP)
        {
            this.CurrentHP = MaxHP;
        }
        if (CurrentHP < 0)
        {
            CurrentHP = -1;
        }
        if (CurrentHP == -1)
        {
            if (Event_Bus.Instance != null)
            {
                Event_Bus.Instance.NotifyGameOver(true);
            }
        }
    }

    private void CheckMaxBomb()
    {
        if (CurrentBomb > MaxBomb)
        {
            this.CurrentBomb = MaxBomb;
        }
        if (CurrentBomb < 0)
        {
            CurrentBomb = 0;
        }

    }

    private void CheckMaxLevel()
    {
        if (CurrentLevel > MaxLevel)
        {
            this.CurrentLevel = MaxLevel;
        }
    }

    private void CheckBombState(bool _bool)
    {
        this.isInBombState = _bool;
    }

    private void CheckLevel()
    {
        if (isInBombState)
        {
            return;
        }//判断是否在放B状态下

        if (TempLevel == CurrentLevel)
        {
            return;
        }//判断TempLevel，以降低性能消耗

        if (CurrentLevel == 0)
        {
            this.NumberOfShottingLine = 1;
            this.NumberOfSender = 2;
            this.PlayerStateMachine.ChangeState(DefaultState);
            TempLevel = CurrentLevel;
        }
        if (CurrentLevel == 1)
        {
            this.NumberOfShottingLine = 3;
            this.NumberOfSender = 3;
            this.PlayerStateMachine.ChangeState(DefaultState);
            TempLevel = CurrentLevel;
        }
        if (CurrentLevel == 2)
        {
            this.NumberOfShottingLine = 5;
            this.NumberOfSender = 4;
            this.PlayerStateMachine.ChangeState(DefaultState);
            TempLevel = CurrentLevel;
        }
        if (CurrentLevel == 3)
        {
            this.NumberOfShottingLine = 7;
            this.NumberOfSender = 5;
            this.PlayerStateMachine.ChangeState(DefaultState);
            TempLevel = CurrentLevel;
        }
    }//检查目前等级，设置弹幕样式


    private void RestrictSelfPositon()
    {
        Vector3 position = transform.position;

        // 限制 X 和 Y 坐标
        position.x = Mathf.Clamp(position.x, -4.3f , 4.3f);
        position.y = Mathf.Clamp(position.y, -5, 5);

        // 更新物体位置
        transform.position = position;
    }

    public void SetBomb(int _amount)
    {
        this.CurrentBomb += _amount;
    }

    public void SetLevel(int _level)
    {
        this.CurrentLevel = _level;

        PlayAudio(AudioClips[4], 1, 0, 1);
    }

    #endregion

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("EnemyBullet"))//中弹逻辑
        {
            this.PlayerStateMachine.ChangeState(DeadState);
        }

        if (other.CompareTag("Enemy"))//敌方体术
        {
            this.PlayerStateMachine.ChangeState(TrueDeadState);
        }
    }
}
