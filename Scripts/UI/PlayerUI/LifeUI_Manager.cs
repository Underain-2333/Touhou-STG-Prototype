using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LifeUI_Manager : MonoBehaviour
{
    [SerializeField] Information_System InformationSystem;

    public TextMeshProUGUI LifeText;

    private int CurrentLife;

    private void Start()
    {
        CurrentLife = InformationSystem.Life;

        if (LifeText != null)
        {
            UpdateLifeText(3);
        }

        InformationSystem.OnLifeUpdate += this.UpdateLifeText;
    }

    private void OnDisable()
    {
        InformationSystem.OnLifeUpdate -= this.UpdateLifeText;
    }
    private void UpdateLifeText(int _newLife)
    {
        if (LifeText != null)
        {
            CurrentLife = _newLife;
            LifeText.text = "Player:" + CurrentLife.ToString() + "/5";
        }
    }
}
