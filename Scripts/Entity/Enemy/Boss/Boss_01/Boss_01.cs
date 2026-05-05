using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Boss_01 : Boss
{
    private float RestoringStartTime;
    public bool isRestoringHP;//用于控制血条恢复效果

    public GameObject SC_05_WarningArea;//符卡5警示区域

    public SC_04_Collider[] SC_04_Colliders;//控制符卡4碰撞箱的启停

    public float SymmetryFactor = 1;//对称系数，为了使符卡的弹幕释放更加多样

    //*******以下三个变量用于在协程中控制boss的移动*******//
    private bool canMoveSmoothly = false;
    private bool canMoveLinearly = false;
    private Vector3 TargetPosition;
    private float MoveTime;
    //************************************************//

    //**********用于控制默认状态1时移动的位置**********//
    [SerializeField] private Vector3[] Default_01_Positions;
    //**********************************************//

    //**********用于控制默认状态2时移动的位置**********//
    [SerializeField] private Vector3[] Default_02_Positions;
    //**********************************************//

    //**********用于控制默认状态3时移动的位置**********//
    [SerializeField] private Vector3[] Default_03_Positions;
    //**********************************************//

    //**********用于控制发动符卡1时移动的位置**********//
    [SerializeField] private Vector3[] SpellCard_01_Positions;
    //**********************************************//

    //**********用于控制发动符卡3时移动的位置**********//
    [SerializeField] private Vector3[] SpellCard_03_Positions;
    //**********************************************//

    private float MinDistance = 0.025f;//目标精度阈值，用于解决SmoothDamp()永远不能达到真实距离的bug

    public Vector3 Velocity = Vector3.zero;//保存Boss01的动量状态，用于控制Boss01的移动

    public B1_DefaultSender_01[] DefaultSenders_01;
    public B1_DefaultSender_02[] DefaultSenders_02;
    public B1_DefaultSender_03[] DefaultSenders_03;
    public B1_SpellCardSender_01[] SpellCardSenders_01;
    public B1_SpellCardSender_02[] SpellCardSenders_02;
    public B1_SpellCardSender_03[] SpellCardSenders_03;
    public B1_SpellCardSender_04[] SpellCardSenders_04;
    public B1_SpellCardSender_05[] SpellCardSenders_05;

    public B1_Restoration_State RestorationState { get; set; }
    public B1_Idle_State IdleState { get; set; }
    public B1_Dead_State DeadState { get; set; }
    public B1_Default_State_01 DefaultState_01 { get; set; }
    public B1_Default_State_02 DefaultState_02 { get; set; }
    public B1_Default_State_03 DefaultState_03 { get; set; }
    public B1_SpellCard_State_01 SpellCardState_01 { get; set; }
    public B1_SpellCard_State_02 SpellCardState_02 { get; set; }
    public B1_SpellCard_State_03 SpellCardState_03 { get; set; }
    public B1_SpellCard_State_04 SpellCardState_04 { get; set; }
    public B1_SpellCard_State_05 SpellCardState_05 { get; set; }

    protected override void Awake()
    {
        base.Awake();

        RestorationState = new B1_Restoration_State(this, this, BossStateMachine, null);
        IdleState = new B1_Idle_State(this, this, BossStateMachine, null);
        DeadState = new B1_Dead_State(this, this, BossStateMachine, null);
        DefaultState_01 = new B1_Default_State_01(this, this, BossStateMachine, DefaultSenders_01);
        DefaultState_02 = new B1_Default_State_02(this, this, BossStateMachine, DefaultSenders_02);
        DefaultState_03 = new B1_Default_State_03(this, this, BossStateMachine, DefaultSenders_03);
        SpellCardState_01 = new B1_SpellCard_State_01(this, this, BossStateMachine, SpellCardSenders_01);
        SpellCardState_02 = new B1_SpellCard_State_02(this, this, BossStateMachine, SpellCardSenders_02);
        SpellCardState_03 = new B1_SpellCard_State_03(this, this, BossStateMachine, SpellCardSenders_03);
        SpellCardState_04 = new B1_SpellCard_State_04(this, this, BossStateMachine, SpellCardSenders_04);
        SpellCardState_05 = new B1_SpellCard_State_05(this, this, BossStateMachine, SpellCardSenders_05);
    }

    protected override void OnEnable()
    {
        base.OnEnable();
    }

    protected override void Start()
    {
        base.Start();

        CurrentHP = 0;

        //**********初始化：关闭符卡5的警示区域**********//
        SC_05_WarningArea.SetActive(false);
        //********************************************//

        //**********初始化：关闭符卡4的碰撞箱**********//
        for (int i = 0; i < SC_04_Colliders.Length; i++)
        {
            SC_04_Colliders[i].gameObject.SetActive(false);
        }
        //******************************************//

        SetActiveOfSenders(DefaultSenders_01, false);
        SetActiveOfSenders(DefaultSenders_02, false);
        SetActiveOfSenders(DefaultSenders_03, false);
        SetActiveOfSenders(SpellCardSenders_01, false);
        SetActiveOfSenders(SpellCardSenders_02, false);
        SetActiveOfSenders(SpellCardSenders_03, false);
        SetActiveOfSenders(SpellCardSenders_04, false);
        SetActiveOfSenders(SpellCardSenders_05, false);

        BossStateMachine.InitializeState(IdleState);
    }

    protected override void Update()
    {
        if (isRestoringHP)
        {
            RestoreHP();
        }

        if (CurrentHP < 0)
        {
            CurrentHP = 0;
        }

        if (canMoveSmoothly)
        {
            MoveSmoothly();
        }

        if (canMoveLinearly)
        {
            MoveLinearly();
        }

        BossStateMachine.CurrentState.Update();
    }

    public void NotifySpellCardAttack(bool _isSpellCardAttacking, string _spellCardName, float _spellCardCoolDown)
    {
        if (Event_Bus.Instance != null)
        {
            SpellCardEventArgs _eventArgs = new SpellCardEventArgs();
            _eventArgs.isSpellCardAttacking = _isSpellCardAttacking;
            _eventArgs.SpellCardName = _spellCardName;
            _eventArgs.SpellCardCoolDown = _spellCardCoolDown;
            Event_Bus.Instance.NotifyBossSpellCardAttack(_eventArgs);
        }
    }


    public void RestoreHP()
    {
        float _elapsed = Time.time - RestoringStartTime;
        float _t = Mathf.Clamp01(_elapsed / 1f);

        float _easedT = 1 - Mathf.Pow(1 - _t, 2);

        CurrentHP = (int)Mathf.Lerp(1, MaxHP, _easedT);

        if (_t >= 1f)
        {
            isRestoringHP = false;
        }
    }
    public void SetRestoringHPInformation(bool _isRestoringHP, int _maxHP)
    {
        isRestoringHP = _isRestoringHP;
        MaxHP = _maxHP;
        RestoringStartTime = Time.time;
    }//血量缓出地恢复


    public void MoveLinearly()
    {
        input = (TargetPosition - transform.position).normalized;
        transform.position += input * MoveSpeed * Time.deltaTime;
    }//线性地Move，与Move()区分！！！
    public void MoveSmoothly()
    {
        if (Vector3.Distance(transform.position, TargetPosition) > MinDistance)
        {
            transform.position = Vector3.SmoothDamp(transform.position, TargetPosition, ref Velocity, MoveTime);
        }
        else
        {
            transform.position = TargetPosition;
        }
    }//平滑地Move，与Move()区分！！！
    public void SetActiveOfSenders(Boss_Sender[] _senders, bool _isActive)
    {
        for (int i = 0; i < _senders.Length; i++)
        {
            _senders[i].SetSenderActive(_isActive);
        }
    }//方便控制Senders的活动情况

    public void SetLinearlyMovingInformation(bool _canMove, Vector3 _target, float _moveSpeed)
    {
        TargetPosition = _target;
        MoveSpeed = _moveSpeed;
        canMoveLinearly = _canMove;
    }
    public void SetSmoothlyMovingInformation(bool _canMove, Vector3 _target, float _moveTime)
    {
        TargetPosition = _target;
        MoveTime = _moveTime;
        canMoveSmoothly = _canMove;
    }
    private void CallSendersShot(Boss_Sender[] _senders,bool _canSendBullet)
    {
        for (int i = 0; i < _senders.Length; i++)
        {
            _senders[i].SetBoolOfCanSendBullet(_canSendBullet);
        }
    }


    public IEnumerator DefaultAttack_01()
    {
        for (int w = 0; w < 10; w++) 
        {
            for (int i = 0; i < Default_01_Positions.Length; i++)
            {
                //********移动到下个位置********//
                SetSmoothlyMovingInformation(true, Default_01_Positions[i], 0.3f);
                yield return new WaitUntil(() => transform.position == TargetPosition);
                canMoveSmoothly = false;
                //****************************//

                PlayAudio(AudioClips[2], 1, 0, 1);

                //**********发射弹幕**********//
                CallSendersShot(DefaultSenders_01, true);
                yield return new WaitForSeconds(2);
                CallSendersShot(DefaultSenders_01, false);
                //****************************//
            }
        }
    }//协程：默认状态1

    public IEnumerator DefaultAttack_02()
    {
        for (int w = 0; w < 10; w++)
        {
            SetSmoothlyMovingInformation(true, Default_02_Positions[2], 0.3f);
            yield return new WaitUntil(() => transform.position == TargetPosition);
            canMoveSmoothly = false;

            CallSendersShot(DefaultSenders_02, true);

            yield return new WaitForSeconds(3);

            for (int i = 0; i < Default_02_Positions.Length; i++)
            {
                SetLinearlyMovingInformation(true, Default_02_Positions[i], 1);
                yield return new WaitUntil(() => transform.position == TargetPosition);
            }
        }
    }//协程：默认状态2

    public IEnumerator DefaultAttack_03()
    {
        SetSmoothlyMovingInformation(true, DefaultPosition, 0.3f);
        yield return new WaitUntil(() => transform.position == TargetPosition);
        canMoveSmoothly = false;

        yield return new WaitForSeconds(2f);

        for (int w = 0; w < 10; w++)
        {
            for (int i = 0; i < Default_03_Positions.Length; i++)
            {
                //********移动到下个位置********//
                SetSmoothlyMovingInformation(true, Default_03_Positions[i], 0.3f);
                yield return new WaitUntil(() => transform.position == TargetPosition);
                canMoveSmoothly = false;
                //****************************//

                yield return new WaitForSeconds(0.4f);

                //**********发射弹幕**********//
                CallSendersShot(DefaultSenders_03, true);

                yield return new WaitForSeconds(0.0001f);

                CallSendersShot(DefaultSenders_03, false);
                //****************************//

                yield return new WaitForSeconds(2f);
            }
        }
    }//协程：默认状态3

    public IEnumerator SpellCardAttack_01()
    {
        for (int w = 0; w < 10; w++)
        {
            //********移动到默认位置********//
            SetSmoothlyMovingInformation(true, DefaultPosition, 0.3f);
            yield return new WaitUntil(() => transform.position == TargetPosition);
            canMoveSmoothly = false;
            //****************************//
            yield return new WaitForSeconds(1f);//等待1秒

            for (int i = 0; i < SpellCard_01_Positions.Length; i++)
            {
                //********移动到下个位置********//
                SetSmoothlyMovingInformation(true, new Vector3(SymmetryFactor * SpellCard_01_Positions[i].x, SpellCard_01_Positions[i].y, 0), 0.18f);
                yield return new WaitUntil(() => transform.position == TargetPosition);
                canMoveSmoothly = false;
                //****************************//

                //**********发射弹幕**********//
                PlayAudio(AudioClips[3], 1, 0, 1);
                CallSendersShot(SpellCardSenders_01, true);
                yield return new WaitUntil(() => SpellCardSenders_01[0].canSendBullt);
                CallSendersShot(SpellCardSenders_01, false);
                //****************************//
            }

            SetSmoothlyMovingInformation(true, DefaultPosition, 0.2f);

            yield return new WaitForSeconds(0.7f);//等待0.7秒

            if (Event_Bus.Instance != null)
            {
                Event_Bus.Instance.NotifyBossBulletMove(true);
            }
            yield return new WaitForSeconds(2f);//等待2秒

            SymmetryFactor *= -1;
        }
    }//协程：符卡1

    public IEnumerator SpellCardAttack_02()
    {
        //********移动到默认位置********//
        SetSmoothlyMovingInformation(true, DefaultPosition, 0.3f);
        yield return new WaitUntil(() => transform.position == TargetPosition);
        canMoveSmoothly = false;
        //****************************//
        yield return new WaitForSeconds(1.5f);//等待1.5秒

        CallSendersShot(SpellCardSenders_02, true);

        yield break;
    }//协程：符卡2

    public IEnumerator SpellCardAttack_03()
    {
        for (int w = 0; w < 10; w++)
        {
            //********移动到默认位置********//
            SetSmoothlyMovingInformation(true, DefaultPosition, 0.3f);
            yield return new WaitUntil(() => transform.position == TargetPosition);
            canMoveSmoothly = false;
            //****************************//

            yield return new WaitForSeconds(1f);//等待1秒

            for (int i = 0; i < SpellCard_03_Positions.Length; i++)
            {
                //*************移动到下一个位置*************//
                SetSmoothlyMovingInformation(true, new Vector3(SymmetryFactor * SpellCard_03_Positions[i].x, SpellCard_03_Positions[i].y, 0), 0.5f);
                yield return new WaitUntil(() => transform.position == TargetPosition);
                canMoveSmoothly = false;

                //*************发射弹幕*************//
                SpellCardSenders_03[0].canSendBullt = true;
                PlayAudio(AudioClips[3], 1, 0, 1);
                yield return new WaitForSeconds(1f);
                SpellCardSenders_03[0].canSendBullt = false;
                yield return new WaitForSeconds(0.25f);
                SpellCardSenders_03[1].canSendBullt = true;
                PlayAudio(AudioClips[3], 1, 0, 1);
                yield return new WaitForSeconds(1f);
                SpellCardSenders_03[1].canSendBullt = false;

                yield return new WaitForSeconds(1f);
            }
            SymmetryFactor *= -1;
        }
    }//协程：符卡3

    public IEnumerator SpellCardAttack_04()
    { 
        SetSmoothlyMovingInformation(true, DefaultPosition, 0.3f);
        yield return new WaitUntil(() => transform.position == TargetPosition);
        canMoveSmoothly = false;
        
        yield return new WaitForSeconds(2f);//等待2秒
        
        for (int i = 0; i < SC_04_Colliders.Length; i++)
        {
            SC_04_Colliders[i].gameObject.SetActive(true);
        }//开启符卡4碰撞箱

        SpellCardSenders_04[0].canSendBullt = true;
        
        yield return new WaitForSeconds(1f);

        SpellCardSenders_04[1].canSendBullt = true;
        
        yield break;
    }//协程：符卡4

    public IEnumerator SpellCardAttack_05()
    {
        SetSmoothlyMovingInformation(true, DefaultPosition, 0.2f);
        yield return new WaitUntil(() => transform.position == TargetPosition);
        canMoveSmoothly = false;

        yield return new WaitForSeconds(3f);//等待3秒

        for (int w = 0; w < 100; w++)
        {
            //********移动玩家上方位置********//
            SetSmoothlyMovingInformation(true, new Vector3(Player.position.x, 4f, 0), 0.06f);
            yield return new WaitUntil(() => transform.position == TargetPosition);
            canMoveSmoothly = false;
            //****************************//

            PlayAudio(AudioClips[5], 1, 0, 1);

            if (Event_Bus.Instance != null)
            {
                Event_Bus.Instance.NotifyBossSlowTime(true);
            }//通知背景变颜色
            SC_05_WarningArea.SetActive(true);
            Time.timeScale = 0.1f;
            yield return new WaitForSecondsRealtime(2f);
            Time.timeScale = 1f;

            PlayAudio(AudioClips[6], 1, 0, 1);

            SC_05_WarningArea.SetActive(false);
            if (Event_Bus.Instance != null)
            {
                Event_Bus.Instance.NotifyBossSlowTime(false);
            }//通知背景恢复颜色


            //**************“下劈”动作**************//
            SetLinearlyMovingInformation(true, new Vector3(TargetPosition.x, -4.5f, 0), 60f);
            CallSendersShot(SpellCardSenders_05, true);
            yield return new WaitUntil(() => transform.position.y < TargetPosition.y);
            canMoveLinearly = false;
            CallSendersShot(SpellCardSenders_05, false);
            //*************************************//

            yield return new WaitForSeconds(2f);
        }
    }//协程：符卡5
}
