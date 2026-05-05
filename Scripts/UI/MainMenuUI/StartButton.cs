using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class StartButton : MonoBehaviour, ISelectHandler
{
    private AudioSource Audio;

    private void Start()
    {
        Audio = GetComponent<AudioSource>();
    }

    public void OnSelect(BaseEventData _eventData)
    {
        PlaySelectAudio();
    }

    private void PlaySelectAudio()
    {
        Audio.Play();
    }
}
