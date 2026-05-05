using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public delegate void SpellCardEventHandler(SpellCardEventArgs _eventArgs);
public class SpellCardEventArgs : EventArgs
{
    //*************此类用于控制符卡的UI更新事件*************//

    public bool isSpellCardAttacking {  get; set; }
    public string SpellCardName { get; set; }
    public float SpellCardCoolDown {  get; set; }
}
