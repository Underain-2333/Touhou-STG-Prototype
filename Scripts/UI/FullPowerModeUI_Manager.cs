using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FullPowerModeUI_Manager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI FullPowerModeUI;

    private bool canShowUI = false;

    private float ShowTimer = 3f;

    private void Start()
    {
        Event_Bus.OnPlayerFullLevel += UpdateUI;

        FullPowerModeUI.enabled = false;
    }

    private void OnDisable()
    {
        Event_Bus.OnPlayerFullLevel -= UpdateUI;
    }

    private void Update()
    {
        if (canShowUI)
        {
            ShowTimer -= Time.deltaTime;
            if (ShowTimer < 0)
            {
                FullPowerModeUI.enabled = false;
                canShowUI = false;
                ShowTimer = 3f;
            }
        }
    }

    private void UpdateUI(bool _canshowUI)
    {
        FullPowerModeUI.enabled = true;

        canShowUI = _canshowUI;

        FullPowerModeUI.text = "Full Power Mode";
    }
}
