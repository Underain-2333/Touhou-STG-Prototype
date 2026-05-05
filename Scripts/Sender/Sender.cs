using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sender : MonoBehaviour
{



    #region Property

    public List<AudioClip> AudioClips;

    public bool canSendBulletInstantly;//瞬间展开弹幕型Sender
    public int AmountOfBulletPerLine;

    public Bullet_ObjectPool BulletObjectPool;

    public GameObject Bullet;
   
    public int AmountOfShottingLine;

    public float AngleOfShottingLine;

    public float Rotation;

    public float AngularVelocity;

    public float AngularAcceleration;

    public float MaxAngularVelocity;
    
    public float SendCoolDown;
    
    protected float CurrentAngle;
    
    protected float CurrentAngularVelocity;

    protected float CurrentTime;

    #endregion

    #region Function

    public virtual void Awake()
    {
        
    }

    public virtual void OnEnable()
    {
        CurrentAngle = Rotation;

        CurrentAngularVelocity = AngularVelocity;

        CurrentTime = SendCoolDown;//创建sender即射击
    }

    public virtual void Start()
    {
        BulletObjectPool = GameObject.FindGameObjectWithTag("BulletObjectPool").GetComponent<Bullet_ObjectPool>();

        CurrentAngle = Rotation;

        CurrentAngularVelocity = AngularVelocity;

        CurrentTime = SendCoolDown;//创建sender即射击

    }

    public virtual void Update()
    {

    }

    public void SetAngleOfShottingLine(float _angle)
    {
        this.AngleOfShottingLine = _angle;
    }

    public void SetAmountOfShottingLine(int _amount)
    {
        this.AmountOfShottingLine = _amount;
    }

    public void SetRotation(float _rotation)
    {
        this.Rotation = _rotation;
        CurrentAngle = Rotation;

    }

    public void SetAngularVelocity(float _angularVelocity)
    {
        this.AngularVelocity = _angularVelocity;

        CurrentAngularVelocity = AngularVelocity;
    }

    public void SetAngularAcceleration(float _angularAcceleration)
    {
        this.AngularAcceleration = _angularAcceleration;
    }

    public void SetSendCoolDown(float _time)
    {
        this.SendCoolDown = _time;
    }


    public virtual void SendBullet()
    { 
        UpdateAngularVelocity();

        UpdateAngle();

        UpdateCurrentTime(Bullet);
    }

    public void PlayAudio(AudioClip _clip, float _volume, float _pan, float _pitch)
    {
        if (PlayAudio_EventBus.Instance != null)
        {
            PlayAudioEventArgs _eventArgs = new PlayAudioEventArgs();

            _eventArgs.Clip = _clip;
            _eventArgs.Volume = _volume;
            _eventArgs.PanStereo = _pan;
            _eventArgs.Pitch = _pitch;

            PlayAudio_EventBus.Instance.NotifyPlayAudioOneShot(_eventArgs);
        }
    }

    #region ShottingLogic

    private void UpdateAngularVelocity()
    {
        CurrentAngularVelocity = CurrentAngularVelocity + AngularAcceleration * Time.deltaTime;
        CurrentAngularVelocity = CheckMaxAngularVelocity(CurrentAngularVelocity);
    }

    private float CheckMaxAngularVelocity(float _currentAngularVelocity)
    {
        if (_currentAngularVelocity > MaxAngularVelocity)
        {
            return _currentAngularVelocity = MaxAngularVelocity;
        }
        else if (_currentAngularVelocity < -MaxAngularVelocity)
        {
            return _currentAngularVelocity = -MaxAngularVelocity;
        }
        return _currentAngularVelocity;
    }

    private void UpdateAngle()
    {
        CurrentAngle = CurrentAngle + CurrentAngularVelocity * Time.deltaTime;
        CurrentAngle = CheckMaxAngle(CurrentAngle);
    }

    private float CheckMaxAngle(float _currentAngle)
    {
        if (Mathf.Abs(_currentAngle) > 720f)
        {
            _currentAngle -= Mathf.Sign(_currentAngle) * 360f;
            return _currentAngle;
        }
        return _currentAngle;
    }

    private void UpdateCurrentTime(GameObject _bullet)
    {
        CurrentTime += Time.deltaTime;
        if (CurrentTime > SendCoolDown)
        {
            CurrentTime -= SendCoolDown;
            SendByCount(AmountOfShottingLine, CurrentAngle, _bullet);
        }
    }

    private void SendByCount(int _count, float _angle, GameObject _bullet)
    {
        float TempAngle = _angle;

        if (_count % 2 == 0)
        {
            TempAngle += AngleOfShottingLine / 2;
        }

        for (int i = 0; i < _count; i++)
        {
            TempAngle += MathF.Pow(-1, i) * i * AngleOfShottingLine;
            SendBullet(_bullet, TempAngle);
        }
    }

    private void SendBullet(GameObject _bullet, float _angle)
    {
        PlayAudio(AudioClips[0], 1, 0, 1);

        if (!canSendBulletInstantly)
        {
            GameObject _newBullet = BulletObjectPool.CreateBullet(_bullet, this.transform.position);

            _newBullet.GetComponent<Bullet>().BulletObjectPool = this.BulletObjectPool;

            _newBullet.transform.rotation = Quaternion.Euler(0, 0, _angle);
        }

        if (canSendBulletInstantly)
        {
            for (int i = 0; i < AmountOfBulletPerLine; i++)
            {
                GameObject _newBullet = BulletObjectPool.CreateBullet(_bullet, this.transform.position);

                _newBullet.GetComponent<Bullet>().BulletObjectPool = this.BulletObjectPool;

                _newBullet.transform.rotation = Quaternion.Euler(0, 0, _angle);

                float _minSpeed = _newBullet.GetComponent<Bullet>().MaxLinearVelocity;
                float _maxSpeed = _newBullet.GetComponent<Bullet>().MinLinearVelocity;

                float _speed = _minSpeed + (_maxSpeed - _minSpeed) * i / (AmountOfBulletPerLine - 1);

                _newBullet.GetComponent<Bullet>().SetLinearVelocity(_speed);
            }
        }
    }

    #endregion


    #endregion
}
