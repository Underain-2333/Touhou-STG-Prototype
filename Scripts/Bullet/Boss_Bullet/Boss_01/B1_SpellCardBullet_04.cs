using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1_SpellCardBullet_04 : Boss_Bullet
{
    [SerializeField] private List<AudioClip> AudioClips;

    //***********用于区分不同颜色***********//
    [SerializeField] private bool is01;
    [SerializeField] private bool is02;

    [SerializeField] private Vector3 DefaultScale;
    [SerializeField] private Vector3 BigScale;//碰到SC_04_Collider后变大的缩放

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        transform.localScale = DefaultScale;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
    }

    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        base.Update();
    }


    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);
        if (other.CompareTag("SC_04_Collider-01") && is01)
        {
            transform.localScale = BigScale;
            PlayAudio(AudioClips[0], 1, 0, 1);
        }

        if (other.CompareTag("SC_04_Collider-02") && is02)
        {
            transform.localScale = BigScale;
            PlayAudio(AudioClips[0], 1, 0, 1);
        }
    }


    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("SC_04_Collider-01") && is01)
        {
            transform.localScale = DefaultScale;
        }
        if (other.CompareTag("SC_04_Collider-02") && is02)
        {
            transform.localScale = DefaultScale;
        }
    }

    private void PlayAudio(AudioClip _clip, float _volume, float _pan, float _pitch)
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
}
