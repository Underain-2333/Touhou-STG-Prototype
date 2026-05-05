using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_SpellCardTextUI : SpellCardTextUI
{
    protected override void Start()
    {
        base.Start();

        SpellCardText.enabled = true;

        Event_Bus.OnPlayerSpellCardAttack += this.ShowSpellCardUI;
        Event_Bus.OnPlayerSpellCardEnd += this.RemoveSpellCardUI;
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        Event_Bus.OnPlayerSpellCardAttack -= this.ShowSpellCardUI;
        Event_Bus.OnPlayerSpellCardEnd -= this.RemoveSpellCardUI;
    }

    protected override void Update()
    {
        base.Update();
    }
}
