using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BombUI_Manager : MonoBehaviour
{
    [SerializeField] Information_System InformationSystem;

    public TextMeshProUGUI BombText;

    private int BombLife;

    private void Start()
    {
        BombLife = InformationSystem.Bomb;

        if (BombText != null)
        {
            UpdateLifeText(3);
        }

        InformationSystem.OnBombUpdate += this.UpdateLifeText;
    }

    private void OnDisable()
    {
        InformationSystem.OnBombUpdate -= this.UpdateLifeText;
    }

    private void UpdateLifeText(int _newBomb)
    {
        if (BombText != null)
        {
            BombLife = _newBomb;
            BombText.text = "Bomb:" + BombLife.ToString() + "/8";
        }
    }
}
