using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossLifeUI_Manager : MonoBehaviour
{
    public Image BossLifeUI;

    [SerializeField] private Boss Boss;
    private float CurrentHP;
    private float MaxHP;

    private void Start()
    {
        CurrentHP = Boss.CurrentHP;
        MaxHP = Boss.MaxHP;
    }

    private void Update()
    {
        UpateUI();
    }

    private void UpateUI()
    {
        MaxHP = Boss.MaxHP;
        CurrentHP = Boss.CurrentHP;
        BossLifeUI.fillAmount = CurrentHP / MaxHP;
    }
}
