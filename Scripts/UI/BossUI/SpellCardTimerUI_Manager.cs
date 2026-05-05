using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SpellCardTimerUI_Manager : MonoBehaviour
{
    private bool canUpdateUI = false;
    private float Timer = 60;

    public TextMeshProUGUI TimerText;

    private void Start()
    {
        Event_Bus.OnBossSpellCardAttack += this.SetTimer;
        Event_Bus.OnBossChangedState += this.SetTimerZero;
    }

    private void OnDisable()
    {
        Event_Bus.OnBossSpellCardAttack -= this.SetTimer;
        Event_Bus.OnBossChangedState -= this.SetTimerZero;
    }

    private void Update()
    {
        if (canUpdateUI)
        {
            Timer -= Time.deltaTime;
            UpdateTimerUI();
        }
    }

    private void SetTimer(SpellCardEventArgs _eventArgs)
    {
        this.canUpdateUI = _eventArgs.isSpellCardAttacking;
        this.Timer = _eventArgs.SpellCardCoolDown;
    }

    private void SetTimerZero(bool _bool)
    {
        canUpdateUI = !_bool;
        TimerText.text = "00";
    }

    private void UpdateTimerUI()
    {
        if ((int)Timer >= 10)
        {
            TimerText.text = ((int)Timer).ToString();
        }
        if ((int)Timer < 10)
        {
            TimerText.text = "0" + ((int)Timer).ToString();
        }
        

        if (Timer < 0)
        {
            Timer = 0;
            canUpdateUI = false;
        }

    }
}
