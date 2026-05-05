using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class SpellCardBonusSystem : MonoBehaviour
{
    //***********此类用于判断是否Spell Card Bonus***********//

    private float SpellCardRemainingTime;

    private int SpellCardScore;

    private bool wasPlayerUsedBomb = false;
    private bool hasPlayerDiedOnce = false;
    private bool isBossSpellCardStart = false;
    private bool isBossSpellCardEnd = false;
    private bool isBossSpellCardBroke = false;

    private void Start()
    {
        Event_Bus.OnBossSpellCardAttack += SetBoolOfIsBossSpellCardStart;
    }

    private void OnDisable()
    {
        Event_Bus.OnPlayerUsedBomb -= SetBoolOfWasPlayerUsedBomb;
        Event_Bus.OnPlayerHasDiedOnce -= SetBoolOfHasPlayerDiedOnce;
        Event_Bus.OnBossSpellCardEnd -= SetBoolOfBossSpellCardEnd;
        Event_Bus.OnBossSpellCardBroke -= SetInformationOfIsBossSpellCardBroke;

        Event_Bus.OnBossSpellCardAttack -= SetBoolOfIsBossSpellCardStart;
    }

    private void Update()
    {
        if (isBossSpellCardStart)
        {
            Event_Bus.OnPlayerUsedBomb += SetBoolOfWasPlayerUsedBomb;
            Event_Bus.OnPlayerHasDiedOnce += SetBoolOfHasPlayerDiedOnce;
            Event_Bus.OnBossSpellCardEnd += SetBoolOfBossSpellCardEnd;
            Event_Bus.OnBossSpellCardBroke += SetInformationOfIsBossSpellCardBroke;
            isBossSpellCardStart = false;
        }

        if (isBossSpellCardEnd)
        {
            CheckSpellCardBonus();
            isBossSpellCardEnd = false;

            Event_Bus.OnPlayerUsedBomb -= SetBoolOfWasPlayerUsedBomb;
            Event_Bus.OnPlayerHasDiedOnce -= SetBoolOfHasPlayerDiedOnce;
            Event_Bus.OnBossSpellCardEnd -= SetBoolOfBossSpellCardEnd;
            Event_Bus.OnBossSpellCardBroke -= SetInformationOfIsBossSpellCardBroke;
        }
    }


    private void CheckSpellCardBonus()
    {
        if (!wasPlayerUsedBomb && !hasPlayerDiedOnce && isBossSpellCardBroke)
        {
            Debug.LogWarning("Spell Card Bonus: " + SpellCardRemainingTime);

            SpellCardScore = (int)(5000 + SpellCardRemainingTime * 1000);

            if (Event_Bus.Instance != null)
            {
                GetInformationEventArgs _eventArgs = new GetInformationEventArgs();

                _eventArgs.Name = "SpellCardBonus";

                _eventArgs.Value = SpellCardScore;

                Event_Bus.Instance.NotifyGetSpellCardScore(_eventArgs);

                Event_Bus.Instance.NotifySpellCardBonus(true, SpellCardScore);
            }

            wasPlayerUsedBomb = false;
            hasPlayerDiedOnce = false;
            isBossSpellCardBroke = false;
        }
        else
        {
            Debug.LogWarning("Spell Card Bonus Failed");

            if (Event_Bus.Instance != null)
            {
                Event_Bus.Instance.NotifySpellCardBonusFailed(true);
            }

            wasPlayerUsedBomb = false;
            hasPlayerDiedOnce = false;
            isBossSpellCardBroke = false;
        }
    }


    private void SetBoolOfWasPlayerUsedBomb(bool _bool)
    {
        wasPlayerUsedBomb = _bool;
    }
    private void SetBoolOfHasPlayerDiedOnce(bool _bool)
    {
        hasPlayerDiedOnce = _bool;
    }
    private void SetBoolOfIsBossSpellCardStart(SpellCardEventArgs _eventArgs)
    {
        isBossSpellCardStart = _eventArgs.isSpellCardAttacking;
    }
    private void SetBoolOfBossSpellCardEnd(bool _bool)
    {
        isBossSpellCardEnd = _bool;
    }
    private void SetInformationOfIsBossSpellCardBroke(bool _bool, float _time)
    {
        isBossSpellCardBroke= _bool;
        SpellCardRemainingTime = _time;
    }
}
