using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreUI_Manager : MonoBehaviour
{
    [SerializeField] Information_System InformationSystem;

    public TextMeshProUGUI ScoreText;

    private int CurrentScore;

    private void Start()
    {
        CurrentScore = InformationSystem.Score;

        if (ScoreText != null)
        {
            UpdateScoreText(CurrentScore);
        }

        InformationSystem.OnScoreUpdate += this.UpdateScoreText;
    }

    private void OnDisable()
    {
        InformationSystem.OnScoreUpdate -= this.UpdateScoreText;
    }

    private void UpdateScoreText(int _newScore)
    {
        if (ScoreText != null)
        {
            CurrentScore = _newScore;
            ScoreText.text = "Score:" + CurrentScore.ToString();
            
        }
    }
}
