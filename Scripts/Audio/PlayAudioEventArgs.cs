using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public delegate void PlayAudioEventHandler(PlayAudioEventArgs _eventArgs);

public class PlayAudioEventArgs : EventArgs
{
    public AudioClip Clip {  get; set; }

    public float Volume {  get; set; }

    public float PanStereo {  get; set; }

    public float Pitch {  get; set; }
}
