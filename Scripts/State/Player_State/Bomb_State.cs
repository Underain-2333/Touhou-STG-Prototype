using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bomb_State : Player_State
{
    public Bomb_State(Player _player, Player_State_Machine _stateMachine, Player_Sender _playerSender) : base(_player, _stateMachine, _playerSender)
    {
    }



    #region Function
    public override void Enter()
    {
        base.Enter();

        Player.PlayerSenderController.CreateSender(PlayerSender, 1, 0.1f, 10, Player.transform);

        StateTimer = 5f;

        Player.cd.enabled = false;

        Player.CdActiveTime = 6f;

        Player.PlayAudio(Player.AudioClips[5], 1, 0, 1);
        Player.PlayAudio(Player.AudioClips[6], 1, 0, 1);

        if (Event_Bus.Instance != null)
        {
            SpellCardEventArgs _eventArgs = new SpellCardEventArgs();
            _eventArgs.SpellCardName = "SpellCard-[XX]";
            Event_Bus.Instance.NotifyPlayerSpellCardAttack(_eventArgs);
        }

        if (Event_Bus.Instance != null)
        {
            Event_Bus.Instance.NotifyPlayerUsedBomb(true);
        }
    }

    public override void Update()
    {
        base.Update();

        Event_Bus.Instance.NotifyPlayerInBombState(true);
        
        StateTimer -= Time.deltaTime;

        Player.Move(Player.LowMoveSpeed);

        if (StateTimer < 0)
        {
            Player.PlayerStateMachine.ChangeState(Player.DefaultState);
        }
    }

    public override void Exit()
    {
        base.Exit();

        Event_Bus.Instance.NotifyPlayerInBombState(false);

        if (Event_Bus.Instance != null)
        {
            Event_Bus.Instance.NotifyPlayerSpellCardEnd(true);
        }

        if (Event_Bus.Instance != null)
        {
            Event_Bus.Instance.NotifyPlayerChangedState();
        }
    }

    #endregion
}
