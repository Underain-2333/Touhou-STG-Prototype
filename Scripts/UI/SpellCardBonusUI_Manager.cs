using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SpellCardBonusUI_Manager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI SpellCardBonusUI;

    private int SpellCardScore;

    private bool canShowUI = false;

    private float ShowTimer = 4f;

    private void Start()
    {
        Event_Bus.OnSpellCardBonus += UpdateUI;

        SpellCardBonusUI.enabled = false;
    }

    private void OnDisable()
    {
        Event_Bus.OnSpellCardBonus -= UpdateUI;
        
    }

    private void Update()
    {
        if (canShowUI)
        {
            ShowTimer -= Time.deltaTime;
            if (ShowTimer < 0)
            {
                SpellCardBonusUI.enabled = false;
                canShowUI = false;
                ShowTimer = 4f;
            }
        }
    }

    private void UpdateUI(bool _canshowUI, int _score)
    {
        SpellCardBonusUI.enabled = true;

        canShowUI = _canshowUI;
        SpellCardScore = _score;

        SpellCardBonusUI.text = "Spell Card Bonus" + "\n" + "+" + SpellCardScore;
    }
}
