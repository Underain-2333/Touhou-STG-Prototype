using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LevelUI_Manager : MonoBehaviour
{
    [SerializeField] Information_System InformationSystem;

    public TextMeshProUGUI LvText;

    private int CurrentLv;

    private void Start()
    {
        CurrentLv = InformationSystem.Level;

        if (LvText != null)
        {
            UpdateLvText(0);
        }

        InformationSystem.OnLevelUpdate += this.UpdateLvText;
    }

    private void OnDisable()
    {
        InformationSystem.OnLevelUpdate -= this.UpdateLvText;
    }

    private void UpdateLvText(int _newLv)
    {
        if (LvText != null)
        {
            CurrentLv = _newLv;
            LvText.text = "Lv." + CurrentLv.ToString();
        }
    }
}
