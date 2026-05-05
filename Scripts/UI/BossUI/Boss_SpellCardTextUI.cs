using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss_SpellCardTextUI : SpellCardTextUI
{
    protected override void Start()
    {
        base.Start();

        Event_Bus.OnBossSpellCardAttack += this.ShowSpellCardUI;
        Event_Bus.OnBossChangedState += this.RemoveSpellCardUI;
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        Event_Bus.OnBossSpellCardAttack -= this.ShowSpellCardUI;
        Event_Bus.OnBossChangedState -= this.RemoveSpellCardUI;
    }

    protected override void Update()
    {
        base.Update();
    }
}
