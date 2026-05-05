using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayAudio_EventBus : MonoBehaviour
{
    //*************音频事件总线*************//

    public static PlayAudio_EventBus Instance;

    public static event System.Action<PlayAudioEventArgs> OnPlayAudioOneShot;

    public static event System.Action<PlayAudioEventArgs> OnPlayAudioLoop;

    public static event System.Action<int> OnPlayBGM;

    public static event System.Action OnAudioAllStop;

    private void Awake()
    {
        Instance = this;
    }

    public void NotifyPlayAudioOneShot(PlayAudioEventArgs _eventArgs)
    {
        OnPlayAudioOneShot?.Invoke(_eventArgs);
    }

    public void NotifyPlayAudioLoop(PlayAudioEventArgs _eventArgs)
    {
        OnPlayAudioLoop?.Invoke(_eventArgs);
    }

    public void NotifyAudioAllStop()
    {
        OnAudioAllStop?.Invoke();
    }

    public void NotifyPlayBGM(int _bgmIndex)
    {
        OnPlayBGM?.Invoke(_bgmIndex);
    }
}
