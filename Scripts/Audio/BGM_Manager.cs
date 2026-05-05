using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BGM_Manager : MonoBehaviour
{
    private float DefaultVolume;

    private AudioSource Audio;

    public List<AudioClip> BGMs;

    private void Start()
    {
        Audio = GetComponent<AudioSource>();

        DefaultVolume = Audio.volume;

        PlayAudio_EventBus.OnPlayBGM += PlayBGM;
        PlayAudio_EventBus.OnAudioAllStop += StopBGM;
        Event_Bus.OnGamePaused += DeclineVolume;
    }

    private void OnDisable()
    {
        PlayAudio_EventBus.OnPlayBGM -= PlayBGM;
        PlayAudio_EventBus.OnAudioAllStop -= StopBGM;
        Event_Bus.OnGamePaused -= DeclineVolume;
    }

    private void PlayBGM(int _bgmIndex)
    {
        Audio.clip = BGMs[_bgmIndex];
        Audio.Play();
        Audio.loop = true;
    }

    private void StopBGM()
    {
        Audio.Stop();
    }

    private void DeclineVolume(bool _canDeclineVolume)
    {
        if (_canDeclineVolume)
        {
            Audio.volume = 0.2f;
        }
        else
        {
            Audio.volume = DefaultVolume;
        }
    }
}
