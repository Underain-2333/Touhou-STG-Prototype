using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckGrazeCollider : MonoBehaviour
{
    //**************建CheckGrazeCollider类以检测Player的擦弹情况**************//

    public Player Player;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("EnemyBullet"))
        {
            if (Event_Bus.Instance != null)
            {
                GetInformationEventArgs _eventArgs = new GetInformationEventArgs();

                _eventArgs.Name = "Grazing";

                _eventArgs.Value = 1;

                Event_Bus.Instance.NotifyPlayerGraze(_eventArgs);
            }//通知全局：Player擦弹！！

            Player.PlayAudio(Player.AudioClips[1], 1, 0, 1);

            SpriteRenderer sr = other.GetComponentInChildren<SpriteRenderer>();
            sr.color = Color.blue;//将已擦弹的弹幕改变颜色
        }
    }
}
