using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dead_BackgroundFX : MonoBehaviour
{
    private SpriteRenderer sr;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        sr.enabled = false;

        Event_Bus.OnPlayerInDeadState += PlayBackgroundFX;
    }

    private void OnDisable()
    {
        Event_Bus.OnPlayerInDeadState -= PlayBackgroundFX;
    }

    private void PlayBackgroundFX(bool _bool)
    {
        sr.enabled = _bool;
    }
}
