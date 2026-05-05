using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SpellCardBonusFailedUI_Manager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI SpellCardBonusFailedUI;

    private bool canShowUI = false;

    private float ShowTimer = 4f;

    private void Start()
    {
        Event_Bus.OnSpellCardBonusFailed += UpdateUI;

        SpellCardBonusFailedUI.enabled = false;
    }

    private void OnDisable()
    {
        Event_Bus.OnSpellCardBonusFailed -= UpdateUI;
        
    }

    private void Update()
    {
        if (canShowUI)
        {
            ShowTimer -= Time.deltaTime;
            if (ShowTimer < 0)
            {
                SpellCardBonusFailedUI.enabled = false;
                canShowUI = false;
                ShowTimer = 4f;
            }
        }
    }

    private void UpdateUI(bool _canshowUI)
    {
        SpellCardBonusFailedUI.enabled = true;

        canShowUI = _canshowUI;

        SpellCardBonusFailedUI.text = "Spell Card Bonus Failed";
    }
}
