using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Information_System_Controller : MonoBehaviour
{
    public Information_System InformationSystem;

    //****************该类用于同一管理InformationSystem和其他类的事件订阅****************//

    private void Start()
    {
        Event_Bus.OnPlayerGetPoint += InformationSystem.UpdateInformation;//订阅全局Player吃点事件

        Event_Bus.OnPlayerGraze += InformationSystem.UpdateInformation;//订阅全局Player擦弹事件

        Event_Bus.OnEnemyDie += InformationSystem.UpdateInformation;//订阅全局Enemy死亡事件

        Event_Bus.OnGetSpellCardScore += InformationSystem.UpdateInformation;//订阅全局符卡得分事件
    }

    private void OnDisable()
    {
        Event_Bus.OnPlayerGetPoint -= InformationSystem.UpdateInformation;

        Event_Bus.OnPlayerGraze -= InformationSystem.UpdateInformation;

        Event_Bus.OnEnemyDie -= InformationSystem.UpdateInformation;

        Event_Bus.OnGetSpellCardScore -= InformationSystem.UpdateInformation;
    }
}
