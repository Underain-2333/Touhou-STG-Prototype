using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SpellCardTextUI : MonoBehaviour
{
    public TextMeshProUGUI SpellCardText;

    protected bool canMoveUI = false;
    protected bool canRemoveUI = false;

    [SerializeField] protected Vector3 DefaultPosition;
    [SerializeField] protected Vector3[] TargetPositions;
    [SerializeField] protected Vector3 RemovePosition;
    [SerializeField] protected RectTransform RectTransform;
    protected Vector3 TempPosition;
    protected Vector3 Velocity;
    protected float MinDistance = 0.1f;

    protected virtual void Start()
    {
        RectTransform.localPosition = DefaultPosition;
    }

    protected virtual void OnDisable()
    {
        
    }

    protected virtual void Update()
    {
        if (canMoveUI)
        {
            MoveUI();
        }

        if (canRemoveUI)
        {
            MoveUI();
        }
    }

    protected virtual void ShowSpellCardUI(SpellCardEventArgs _eventArgs)
    {
        SpellCardText.text = _eventArgs.SpellCardName;

        RectTransform.localPosition = DefaultPosition;

        StartCoroutine(ShowUI());
    }
    protected virtual void RemoveSpellCardUI(bool _bool)
    {
        StartCoroutine(RemoveUI());
    }

    protected virtual void MoveUI()
    {
        if (Vector3.Distance(RectTransform.localPosition, TempPosition) > MinDistance)
        {
            RectTransform.localPosition = Vector3.SmoothDamp(RectTransform.localPosition, TempPosition, ref Velocity, 0.3f);
        }
        else
        {
            RectTransform.localPosition = TempPosition;
        }
    }

    protected virtual IEnumerator ShowUI()
    {
        for (int i = 0; i < TargetPositions.Length; i++)
        {
            TempPosition = TargetPositions[i];
            canMoveUI = true;

            yield return new WaitUntil(() => RectTransform.localPosition == TempPosition);

            canMoveUI = false;
        }
        yield break;
    }

    protected virtual IEnumerator RemoveUI()
    {
        TempPosition = RemovePosition;
        canRemoveUI = true;
        yield return new WaitUntil(() => RectTransform.localPosition == TempPosition);

        canRemoveUI = false;

        yield break;
    }
}
