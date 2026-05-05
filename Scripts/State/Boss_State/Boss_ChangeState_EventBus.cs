using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss_ChangeState_EventBus : MonoBehaviour
{
    //*************Boss切换状态事件总线（用于通知BossStateController来控制Boss状态）*************//

    public static Boss_ChangeState_EventBus Instance;

    public static event System.Action OnDefaultStateChange;

    public static event System.Action OnSpellCardStateChange;

    private void Awake()
    {
        Instance = this;
    }

    public void NotifyChangeToNextDefaultState()
    {
        OnDefaultStateChange?.Invoke();
    }

    public void NotifyChangeToNextSpellCardState()
    {
        OnSpellCardStateChange?.Invoke();
    }
}
