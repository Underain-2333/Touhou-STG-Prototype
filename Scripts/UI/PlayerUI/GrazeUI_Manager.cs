using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GrazeUI_Manager : MonoBehaviour
{
    [SerializeField] Information_System InformationSystem;

    public TextMeshProUGUI GrazeText;

    private int CurrentGraze;

    private void Start()
    {
        CurrentGraze = InformationSystem.Graze;

        if (GrazeText != null)
        {
            UpdateGrazeText(0);
        }

        InformationSystem.OnGrazeUpdate += this.UpdateGrazeText;
    }

    private void OnDisable()
    {
        InformationSystem.OnGrazeUpdate -= this.UpdateGrazeText;
    }

    private void UpdateGrazeText(int _newGraze)
    {
        if (GrazeText != null)
        {
            CurrentGraze = _newGraze;
            GrazeText.text = "Graze:" + CurrentGraze.ToString();
        }
    }
}
