using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrueDead_State : Player_State
{
    public TrueDead_State(Player _player, Player_State_Machine _stateMachine, Player_Sender _playerSender) : base(_player, _stateMachine, _playerSender)
    {
    }

    public override void Enter()
    {
        base.Enter();

        Player.PlayAudio(Player.AudioClips[0], 1, 0, 1);

        StateTimer = 1;

        if (Event_Bus.Instance != null)
        {
            Event_Bus.Instance.NotifyPlayerHasDiedOnce(true);
        }
    }

    public override void Update()
    {
        base.Update();

        StateTimer -= Time.deltaTime;

        Player.cd.enabled = false;

        Player.GrazeCollider.enabled = false;

        Player.fx.PlayDieFx(1);

        if (StateTimer < 0)
        {
            Player.PlayerStateMachine.ChangeState(Player.RestorationState);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}
