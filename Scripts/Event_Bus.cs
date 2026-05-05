using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_Bus : MonoBehaviour
{
    //*************事件总线*************//

    public static Event_Bus Instance;

    public static event System.Action<GetInformationEventArgs> OnEnemyDie;

    public static event System.Action<GetInformationEventArgs> OnPlayerGetPoint;

    public static event System.Action<GetInformationEventArgs> OnPlayerGraze;

    public static event System.Action<GetInformationEventArgs> OnGetSpellCardScore;

    public static event System.Action<EnemySpawnEventArgs> OnEnemySpawn;

    public static event System.Action<PlayerEnterAreaEventArgs> OnPlayerEnterArea;

    public static event System.Action<bool> OnPlayerInBombState;

    public static event System.Action<bool> OnPlayerInDeadState;

    public static event System.Action OnPlayerChangedState;

    public static event System.Action<bool> OnBossBulletMove;

    public static event System.Action<bool> OnBossChangedState;

    public static event System.Action<SpellCardEventArgs> OnBossSpellCardAttack;

    public static event System.Action<SpellCardEventArgs> OnPlayerSpellCardAttack;

    public static event System.Action<bool> OnPlayerSpellCardEnd;

    //***********用于判断是否Spell Card Bonus***********//
    public static event System.Action<bool> OnPlayerUsedBomb;

    public static event System.Action<bool> OnPlayerHasDiedOnce;

    public static event System.Action<bool, float> OnBossSpellCardBroke;
    //************************************************//

    public static event System.Action<bool> OnBossSpellCardEnd;

    public static event System.Action<bool, int> OnSpellCardBonus;

    public static event System.Action<bool> OnSpellCardBonusFailed;

    public static event System.Action<bool> OnBossSlowTime;

    public static event System.Action<bool> OnPlayerFullLevel;

    public static event System.Action<bool> OnGamePaused;

    public static event System.Action<bool> OnGameOver;

    public static event System.Action<bool> OnStageClear;

    private void Awake()
    {
        Instance = this;
    }
    //*************全局事件：Enemy死亡*************//
    public void NotifyEnemyDead(GetInformationEventArgs _eventArgs)
    {
        OnEnemyDie?.Invoke(_eventArgs);
    }

    //*************全局事件：Player吃点*************//
    public void NotifyPlayerGetPoint(GetInformationEventArgs _eventArgs)
    {
        OnPlayerGetPoint?.Invoke(_eventArgs);
    }

    //*************全局事件：生成敌人*************//
    public void NotifyEnemySpawn(EnemySpawnEventArgs _eventArgs)
    {
        OnEnemySpawn?.Invoke(_eventArgs);
    }

    //*************全局事件：Player放B*************//
    public void NotifyPlayerInBombState(bool _bool)
    {
        OnPlayerInBombState?.Invoke(_bool);
    }

    //*************全局事件：Player擦弹*************//
    public void NotifyPlayerGraze(GetInformationEventArgs _eventArgs)
    {
        OnPlayerGraze?.Invoke(_eventArgs);
    }

    //*************全局事件：Player进入自动收点区域*************//
    public void NotifyPlayerEnterArea(PlayerEnterAreaEventArgs _eventArgs)
    {
        OnPlayerEnterArea?.Invoke(_eventArgs);
    }

    //*************全局事件：Player切换状态（通知PlayerSender自毁）*************//
    public void NotifyPlayerChangedState()
    {
        OnPlayerChangedState?.Invoke();
    }

    //*************全局事件：Boss通知弹幕移动*************//
    public void NotifyBossBulletMove(bool _bool)
    {
        OnBossBulletMove?.Invoke(_bool);
    }

    //*************全局事件：Boss切换状态（通知Boss的弹幕自毁）*************//
    public void NotifyBossChangedState(bool _bool)
    {
        OnBossChangedState?.Invoke(_bool);
    }

    //*************全局事件：Boss发动符卡*************//
    public void NotifyBossSpellCardAttack(SpellCardEventArgs _eventArgs)
    {
        OnBossSpellCardAttack?.Invoke(_eventArgs);
    }

    //***************以下三个事件用于给SpellCardBonusSystem判断符卡收取情况***************//
    public void NotifyPlayerUsedBomb(bool _bool)
    {
        OnPlayerUsedBomb?.Invoke(_bool);
    }

    public void NotifyPlayerHasDiedOnce(bool _bool)
    {
        OnPlayerHasDiedOnce?.Invoke(_bool);
    }

    public void NotifyBossSpellCardBroke(bool _bool, float _time)
    {
        OnBossSpellCardBroke?.Invoke(_bool, _time);
    }

    //*************全局事件：Boss符卡结束*************//
    public void NotifyBossSpellCardEnd(bool _bool)
    {
        OnBossSpellCardEnd?.Invoke(_bool);
    }

    //*************全局事件：SpellCardBonus*************//
    public void NotifySpellCardBonus(bool _bool, int _score)
    {
        OnSpellCardBonus?.Invoke(_bool, _score);
    }

    //*************全局事件：SpellCardBonusFailed*************//
    public void NotifySpellCardBonusFailed(bool _bool)
    {
        OnSpellCardBonusFailed?.Invoke(_bool);
    }

    //*************全局事件：得到符卡分数*************//
    public void NotifyGetSpellCardScore(GetInformationEventArgs _eventArgs)
    {
        OnGetSpellCardScore?.Invoke(_eventArgs);
    }

    //*************全局事件：Player处于决死结界（通知背景变红色）*************//
    public void NotifyPlayerInDeadState(bool _bool)
    {
        OnPlayerInDeadState?.Invoke(_bool);
    }

    //*************全局事件：Boss发动时缓（通知背景变白色）*************//
    public void NotifyBossSlowTime(bool _bool)
    {
        OnBossSlowTime?.Invoke(_bool);
    }

    //*************全局事件：Player满级*************//
    public void NotifyPlayerFullLevel(bool _bool)
    {
        OnPlayerFullLevel?.Invoke(_bool);
    }

    //*************全局事件：Player发动符卡（通知符卡UI）*************//
    public void NotifyPlayerSpellCardAttack(SpellCardEventArgs _eventArgs)
    {
        OnPlayerSpellCardAttack?.Invoke(_eventArgs);
    }

    //*************全局事件：Player结束符卡（通知符卡UI）*************//
    public void NotifyPlayerSpellCardEnd(bool _bool)
    {
        OnPlayerSpellCardEnd?.Invoke(_bool);
    }

    //*************全局事件：游戏暂停（修复Player处于决死结界，但游戏暂停的bug）*************//
    public void NotifyGamePaused(bool _bool)
    {
        OnGamePaused?.Invoke(_bool);
    }

    //*************全局事件：游戏失败*************//
    public void NotifyGameOver(bool _bool)
    {
        OnGameOver?.Invoke(_bool);
    }

    //*************全局事件：游戏通关*************//
    public void NotifyStageClear(bool _bool)
    {
        OnStageClear?.Invoke(_bool);
    }
}
