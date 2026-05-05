using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Player_SenderController : MonoBehaviour
{
    #region Property

    private PlayerSender_ObjectPool PlayerSenderObjectPool;

    private int AmountOfSender;

    private int AmountOfShottingLine;

    private float DistanceBetweenSenders;

    private Player_Sender CurrentSender;

    #endregion

    #region Function

    private void Start()
    {
        PlayerSenderObjectPool = GameObject.FindGameObjectWithTag("PlayerSenderObjectPool").GetComponent<PlayerSender_ObjectPool>();
    }

    public void CreateSender(Player_Sender _sender, int _amount, float _distance, int _amountOfShottingLine, Transform _parent)
    {
        GameObject senderCreated;
        
        CurrentSender = _sender;

        AmountOfSender = _amount;

        DistanceBetweenSenders = _distance;

        AmountOfShottingLine = _amountOfShottingLine;

        float _tempDistance = 0;

        if (AmountOfSender % 2 == 0)
        {
            _tempDistance += DistanceBetweenSenders / 2;
        }
        
        for (int i = 0; i < AmountOfSender; i++)
        {
            _tempDistance += MathF.Pow(-1, i) * i * DistanceBetweenSenders;

            senderCreated = PlayerSenderObjectPool.CreateSender(CurrentSender.gameObject, _parent);

            Player_Sender _newSender = senderCreated.GetComponent<Player_Sender>();

            _newSender.PlayerSenderObjectPool = this.PlayerSenderObjectPool;

            _newSender.SetAmountOfShottingLine(AmountOfShottingLine);

            senderCreated.transform.localPosition = new Vector3(_tempDistance, 0, 0);
        }
   }

    //public void DestroySender()
    //{
    //    Transform _parent = transform.parent;

    //    int _childCount = _parent.childCount;

    //    for (int i = 0; i < _childCount; i++)
    //    {
    //        if (_parent.transform.GetChild(i).CompareTag("PlayerSender"))
    //        {
    //            Transform _child = _parent.transform.GetChild(i);

    //            PlayerSenderObjectPool.Destroy(_child.gameObject);
    //        }
    //    }

    //}


    #endregion

}
