using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_State 
{
    public Player_State(Player _player, Player_State_Machine _stateMachine, Player_Sender _playerSender)
    {
        this.Player = _player;
        this.PlayerStateMachine = _stateMachine;
        this.PlayerSender = _playerSender;
    }//¹¹ÔìÆ÷


    #region Property

    protected Player Player {get; private set;}

    protected Player_State_Machine PlayerStateMachine {get; private set;}

    protected Player_Sender PlayerSender { get; private set;}

    protected float StateTimer;

    #endregion

    #region Function

    public virtual void Enter()
    {

    }

    public virtual void Update()
    {
        Player.CdActiveTime -= Time.deltaTime;//ÎÞµÐÖ¡

        if (Player.CdActiveTime < 0)
        {
            Player.cd.enabled = true;

            Player.GrazeCollider.enabled = true;
        }
    }

    public virtual void Exit()
    {
        
    }


    #endregion
}

