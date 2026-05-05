using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LowSpeed_State : Player_State
{
    public LowSpeed_State(Player _player, Player_State_Machine _stateMachine, Player_Sender _playerSender) : base(_player, _stateMachine, _playerSender)
    {
    }

    #region Function
    public override void Enter()
    {
        base.Enter();

        Player.PlayerSenderController.CreateSender(PlayerSender, Player.NumberOfSender, Player.DistanceBetweenSenders, 1,Player.transform);

        Player.HitBox.SetActive(true);
    }

    public override void Update()
    {
        base.Update();

        Player.Move(Player.LowMoveSpeed);


        if (Input.GetKeyUp(KeyCode.LeftShift))//松开左shift回到默认状态
        {
            Player.PlayerStateMachine.ChangeState(Player.DefaultState);
        }

        if (Input.GetKeyDown(KeyCode.X) && Player.CurrentBomb > 0)//按x放b
        {
            Player.SetBomb(-1);

            Player.PlayerStateMachine.ChangeState(Player.BombState);
        }
    }

    public override void Exit()
    {
        base.Exit();

        if (Event_Bus.Instance != null)
        {
            Event_Bus.Instance.NotifyPlayerChangedState();
        }

        GameObject _hitBox = GameObject.FindGameObjectWithTag("HitBox");

        Player.HitBox.SetActive(false);
    }

    #endregion 
}
