using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeSlow_BackgroundFX : MonoBehaviour
{
    private SpriteRenderer sr;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        sr.enabled = false;

        Event_Bus.OnBossSlowTime += PlayBackgroundFX;
    }

    private void OnDisable()
    {
        Event_Bus.OnBossSlowTime -= PlayBackgroundFX;
    }

    private void PlayBackgroundFX(bool _bool)
    {
        sr.enabled = _bool;
    }
}
