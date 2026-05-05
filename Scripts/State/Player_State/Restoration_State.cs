using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Restoration_State : Player_State
{
    public Restoration_State(Player _player, Player_State_Machine _stateMachine, Player_Sender _playerSender) : base(_player, _stateMachine, _playerSender)
    {
    }

    public override void Enter()
    {
        base.Enter();

        Player.SetHP(-1);

        Player.SetDefaultPosition(Player.DefaultPosition - new Vector3(0, 3, 0));

        Player.CdActiveTime = 3;

        Player.fx.PlayUnhitFx(Player.CdActiveTime);
    }

    public override void Update()
    {
        base.Update();

        Player.transform.position += new Vector3(0, 0.003f, 0);



        if (Player.transform.position.y > Player.DefaultPosition.y)
        {

            Player.PlayerStateMachine.ChangeState(Player.DefaultState);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }

}
