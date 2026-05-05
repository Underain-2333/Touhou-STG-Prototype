using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public delegate void GetInformationEventHandler(GetInformationEventArgs _eventArgs);

public class GetInformationEventArgs : EventArgs
{
    public string Name { get; set; }

    public int Value { get; set; }    
}
