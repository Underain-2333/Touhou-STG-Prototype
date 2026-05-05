using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Audio_Manager : MonoBehaviour
{
    private const int AUDIO_CHANNEL_NUM = 12;
    private struct CHANNEL
    {
        public AudioSource channel;
        public float keyOnTime;
    }
    private CHANNEL[] m_channels;

    private void Awake()
    {
        m_channels = new CHANNEL[AUDIO_CHANNEL_NUM];
        for (int i = 0; i < AUDIO_CHANNEL_NUM; i++)
        {
            m_channels[i].channel = gameObject.AddComponent<AudioSource>();
            m_channels[i].keyOnTime = 0;
        }
    }

    private void Start()
    {
        PlayAudio_EventBus.OnPlayAudioOneShot += this.PlayOneShot;
        PlayAudio_EventBus.OnPlayAudioLoop += this.PlayLoop;
        PlayAudio_EventBus.OnAudioAllStop += this.StopAll;
    }

    private void OnDisable()
    {
        PlayAudio_EventBus.OnPlayAudioOneShot -= this.PlayOneShot;
        PlayAudio_EventBus.OnPlayAudioLoop -= this.PlayLoop;
        PlayAudio_EventBus.OnAudioAllStop -= this.StopAll;
    }

    public void PlayOneShot(PlayAudioEventArgs _eventArgs)
    {
        AudioClip _clip = _eventArgs.Clip;
        float _volume = _eventArgs.Volume;
        float _pan = _eventArgs.PanStereo;
        float _pitch = _eventArgs.Pitch;

        for (int i = 0; i < m_channels.Length; i++)
        {
            if (m_channels[i].channel.isPlaying && m_channels[i].channel.clip == _clip && m_channels[i].keyOnTime >= Time.time - 0.2f)
            {
                return;
            }
        }
        int _oldest = -1;
        float _time = 10000000000.0f;
        for (int i = 0; i < m_channels.Length; i++)
        {
            if (m_channels[i].channel.loop == false && m_channels[i].channel.isPlaying && m_channels[i].keyOnTime < _time)
            {
                _oldest = i;
                _time = m_channels[i].keyOnTime;
            }
            if (!m_channels[i].channel.isPlaying)
            {
                m_channels[i].channel.clip = _clip;
                m_channels[i].channel.volume = _volume;
                m_channels[i].channel.panStereo = _pan;
                m_channels[i].channel.loop = false;
                m_channels[i].channel.pitch = _pitch;
                m_channels[i].channel.Play();
                m_channels[i].keyOnTime = Time.time;
                return;
            }
        }
        if (_oldest >= 0)
        {
            m_channels[_oldest].channel.clip = _clip;
            m_channels[_oldest].channel.volume = _volume;
            m_channels[_oldest].channel.panStereo = _pan;
            m_channels[_oldest].channel.loop = false;
            m_channels[_oldest].channel.pitch = _pitch;
            m_channels[_oldest].channel.Play();
            m_channels[_oldest].keyOnTime = Time.time;
            return;
        }
        return;
    }

    public void PlayLoop(PlayAudioEventArgs _eventArgs)
    {
        AudioClip _clip = _eventArgs.Clip;
        float _volume = _eventArgs.Volume;
        float _pan = _eventArgs.PanStereo;
        float _pitch = _eventArgs.Pitch;

        for (int i = 0; i < m_channels.Length; i++)
        {
            if (!m_channels[i].channel.isPlaying)
            {
                m_channels[i].channel.clip = _clip;
                m_channels[i].channel.volume = _volume;
                m_channels[i].channel.panStereo = _pan;
                m_channels[i].channel.loop = true;
                m_channels[i].channel.pitch = _pitch;
                m_channels[i].channel.Play();
                m_channels[i].keyOnTime = Time.time;
                return;
            }
        }
        return;
    }

    public void StopAll()
    {
        foreach(CHANNEL channel in m_channels)
        {
            channel.channel.Stop();
        }
    }

    public void Stop(int _id)
    {
        if (_id >= 0 && _id < m_channels.Length)
        {
            m_channels[_id].channel.Stop();
        }
    }
}
