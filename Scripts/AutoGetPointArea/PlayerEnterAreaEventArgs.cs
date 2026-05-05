using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public delegate void PlayerEnterAreaEventHandler(PlayerEnterAreaEventArgs _eventArgs);

public class PlayerEnterAreaEventArgs : EventArgs
{
    public bool isPlayerInArea {  get; set; }

    public Transform PlayerTransform { get; set; }

}
