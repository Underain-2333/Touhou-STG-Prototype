using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Default_State : Player_State
{
    public Default_State(Player _player, Player_State_Machine _stateMachine, Player_Sender _playerSender) : base(_player, _stateMachine, _playerSender)
    {
    }




    #region Function
    public override void Enter()
    {
        base.Enter();

        Player.PlayerSenderController.CreateSender(PlayerSender, 1, 0, Player.NumberOfShottingLine, Player.transform);

    }

    public override void Update()
    {
        base.Update();

        Player.Move(Player.MoveSpeed);


        if (Input.GetKey(KeyCode.LeftShift))//按左shift进入低速模式
        {
            Player.PlayerStateMachine.ChangeState(Player.LowSpeedState);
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
    }

    #endregion 
}
