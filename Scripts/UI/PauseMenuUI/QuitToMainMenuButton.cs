using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class QuitToMainMenuButton : MonoBehaviour, ISelectHandler
{
    [SerializeField] private AudioSource Audio;

    public void OnSelect(BaseEventData _eventData)
    {
        PlaySelectAudio();
    }

    private void PlaySelectAudio()
    {
        Audio.Play();
    }
}
