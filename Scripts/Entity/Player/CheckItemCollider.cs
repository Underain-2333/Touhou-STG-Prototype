using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckItemCollider : MonoBehaviour
{
    //**************建CheckItemCollider类以解决Player无敌状态下无法捡p点等问题**************//

    public Player Player;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("P_Point"))
        {
            if (Event_Bus.Instance != null)
            {
                GetInformationEventArgs _eventArgs = new GetInformationEventArgs();

                _eventArgs.Name = "P_Point";

                _eventArgs.Value = 10;

                Event_Bus.Instance.NotifyPlayerGetPoint(_eventArgs);
            }//通知全局：Player得到了P点！！
        }

        if (other.CompareTag("B_Point"))
        {
            if (Event_Bus.Instance != null)
            {
                GetInformationEventArgs _eventArgs = new GetInformationEventArgs();

                _eventArgs.Name = "B_Point";

                _eventArgs.Value = 1;

                Event_Bus.Instance.NotifyPlayerGetPoint(_eventArgs);
            }//通知全局：Player得到了B点！！

            Player.PlayAudio(Player.AudioClips[2], 1, 0, 1);
        }

        if (other.CompareTag("Up_Point"))
        {
            if (Event_Bus.Instance != null)
            {
                GetInformationEventArgs _eventArgs = new GetInformationEventArgs();

                _eventArgs.Name = "Up_Point";

                _eventArgs.Value = 1;

                Event_Bus.Instance.NotifyPlayerGetPoint(_eventArgs);
            }//通知全局：Player得到了Up点！！

            Player.PlayAudio(Player.AudioClips[3], 1, 0, 1);
        }
    }
}
