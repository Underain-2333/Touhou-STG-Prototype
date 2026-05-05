using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss_01_State_Controller : MonoBehaviour
{
    //**********此类用于统一管控Boss_01的状态切换**********//

    public Boss_01 Boss;

    private Coroutine DefaultStateCoroutine;
    private Coroutine SpellCardStateCoroutine;

    private bool isDefaultStateChanged = false;
    private bool isSpellCardStateChanged = false;

    private void Start()
    {
        Boss_ChangeState_EventBus.OnDefaultStateChange += this.OnChangeDefaultState;
        Boss_ChangeState_EventBus.OnSpellCardStateChange += this.OnChangeSpellCardState;
    }

    private void OnDisable()
    {
        Boss_ChangeState_EventBus.OnDefaultStateChange -= this.OnChangeDefaultState;
        Boss_ChangeState_EventBus.OnSpellCardStateChange -= this.OnChangeSpellCardState;
    }

    private void OnChangeDefaultState()
    {
        isDefaultStateChanged = true;
        if (DefaultStateCoroutine == null)
        {
            DefaultStateCoroutine = StartCoroutine(ChangeDefaultState());
        }
        else
        {

        }
    }

    private void OnChangeSpellCardState()
    {
        isSpellCardStateChanged = true;
        if (SpellCardStateCoroutine == null)
        {
            SpellCardStateCoroutine = StartCoroutine(ChangeSpellCardState());
        }
        else
        {

        }
    }

    private IEnumerator ChangeDefaultState()
    {
        Boss.BossStateMachine.ChangeState(Boss.DefaultState_01);
        isDefaultStateChanged = false;
        yield return new WaitUntil(() => isDefaultStateChanged);

        Boss.BossStateMachine.ChangeState(Boss.DefaultState_02);
        isDefaultStateChanged = false;
        yield return new WaitUntil(() => isDefaultStateChanged);

        Boss.BossStateMachine.ChangeState(Boss.DefaultState_02);
        isDefaultStateChanged = false;
        yield return new WaitUntil(() => isDefaultStateChanged);

        Boss.BossStateMachine.ChangeState(Boss.DefaultState_03);
        isDefaultStateChanged = false;
        yield return new WaitUntil(() => isDefaultStateChanged);

        Boss.BossStateMachine.ChangeState(Boss.DefaultState_03);
        isDefaultStateChanged = false;
        yield return new WaitUntil(() => isDefaultStateChanged);

        yield break;
    }

    private IEnumerator ChangeSpellCardState()
    {
        Boss.BossStateMachine.ChangeState(Boss.SpellCardState_01);
        isSpellCardStateChanged = false;
        yield return new WaitUntil(() => isSpellCardStateChanged);

        Boss.BossStateMachine.ChangeState(Boss.SpellCardState_02);
        isSpellCardStateChanged = false;
        yield return new WaitUntil(() => isSpellCardStateChanged);

        Boss.BossStateMachine.ChangeState(Boss.SpellCardState_03);
        isSpellCardStateChanged = false;
        yield return new WaitUntil(() => isSpellCardStateChanged);

        Boss.BossStateMachine.ChangeState(Boss.SpellCardState_04);
        isSpellCardStateChanged = false;
        yield return new WaitUntil(() => isSpellCardStateChanged);

        Boss.BossStateMachine.ChangeState(Boss.SpellCardState_05);
        isSpellCardStateChanged = false;
        yield break;
    }
}
