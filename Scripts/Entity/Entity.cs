using System.Collections.Generic;
using UnityEngine;


public class Entity : MonoBehaviour
{
    #region Property

    public Item_ObjectPool ItemObjectPool;

    public float MoveSpeed;

    public int CurrentHP;

    public int MaxHP;

    public GameObject[] Items;

    public List<AudioClip> AudioClips;

    public Vector3 DefaultPosition;

    public Vector3 input;

    public Collider cd;

    public EntityFX fx;

    #endregion

    #region Function

    protected virtual void Awake()
    {
        cd = GetComponent<Collider>();

        fx = GetComponentInChildren<EntityFX>();
    }

    protected virtual void OnEnable()
    {
        CurrentHP = MaxHP;

        ItemObjectPool = GameObject.FindGameObjectWithTag("ItemObjectPool").GetComponent<Item_ObjectPool>();
    }

    protected virtual void Start()
    {

    }
    protected virtual void Update()
    {

    }

    public void SetMoveSpeed(float _speed)
    {
        this.MoveSpeed = _speed;
    }

    public void SetMaxHP(int _maxHP)
    {
        this.MaxHP = _maxHP;
    }

    public void SetHP(int _amount)
    {
        this.CurrentHP += _amount;
    }

    public void SetDefaultPosition(Vector2 _position)
    {
        this.transform.position = _position;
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

    public virtual void Move(float _moveSpeed)
    {

    }

    protected void CreateItem()
    {
        int _itemCount = Items.Length;
        for (int i = 0; i < _itemCount; i++)
        {
            Vector3 _randomCirclePosition = UnityEngine.Random.insideUnitCircle * 1;

            Vector3 _spawnPosition = transform.position + new Vector3(_randomCirclePosition.x, _randomCirclePosition.y, 0);

            GameObject _newItem = ItemObjectPool.CreateItem(Items[i], _spawnPosition);

            _newItem.GetComponent<Item>().ItemObjectPool = this.ItemObjectPool;
        }
    }

    #endregion
}

