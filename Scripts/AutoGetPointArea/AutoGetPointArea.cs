using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoGetPointArea : MonoBehaviour
{

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (Event_Bus.Instance != null)
            {
                PlayerEnterAreaEventArgs _eventArgs = new PlayerEnterAreaEventArgs();

                _eventArgs.isPlayerInArea = true;

                _eventArgs.PlayerTransform = other.transform;

                Event_Bus.Instance.NotifyPlayerEnterArea(_eventArgs);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (Event_Bus.Instance != null)
            {
                PlayerEnterAreaEventArgs _eventArgs = new PlayerEnterAreaEventArgs();

                _eventArgs.isPlayerInArea = false;

                _eventArgs.PlayerTransform = null;

                Event_Bus.Instance.NotifyPlayerEnterArea(_eventArgs);
            }
        }
    }
}
