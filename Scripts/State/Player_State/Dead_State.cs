using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dead_State : Player_State
{
    public Dead_State(Player _player, Player_State_Machine _stateMachine, Player_Sender _playerSender) : base(_player, _stateMachine, _playerSender)
    {
    }

    public override void Enter()
    {
        base.Enter();

        StateTimer = 0.5f;

        Time.timeScale = 0;

        if (Event_Bus.Instance != null)
        {
            Event_Bus.Instance.NotifyPlayerInDeadState(true);
        }
    }

    public override void Update()
    {
        base.Update();

        if (!Player.isPaused)
        {
            StateTimer -= Time.unscaledDeltaTime;
        }

        if (StateTimer >= 0 && Input.GetKeyDown(KeyCode.X) && Player.CurrentBomb > 0)//中弹后0.5秒内按下x直接放B，并免死一次
        {
            Player.SetBomb(-1);

            Player.PlayerStateMachine.ChangeState(Player.BombState);
        }

        if(StateTimer < 0)
        {
            Player.PlayerStateMachine.ChangeState(Player.TrueDeadState);
        }
    }

    public override void Exit()
    {
        base.Exit();

        Time.timeScale = 1;

        if (Event_Bus.Instance != null)
        {
            Event_Bus.Instance.NotifyPlayerInDeadState(false);
        }
    }
}
