using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Information_System : MonoBehaviour
{
    //**********控制等级升级（一次性bool量）**********//
    private bool hasLevelUp_01;
    private bool hasLevelUp_02;
    private bool hasLevelUp_03;
    //*********************************************//

    public int Score;//分数

    public int Life;//残机数
    private int TempLife;

    public int Bomb;//B点
    private int TempBomb;

    public int Level;//等级
    private int TempLevel;

    public int Graze;//擦弹

    public Player Player;

    public delegate void ScoreUpdate(int _newsScore);
    public event ScoreUpdate OnScoreUpdate;

    public delegate void LifeUpdate(int _newLife);
    public event LifeUpdate OnLifeUpdate;

    public delegate void BombUpdate(int _newBomb);
    public event BombUpdate OnBombUpdate;

    public delegate void LevelUpdate(int _newLevel);
    public event LevelUpdate OnLevelUpdate;

    public delegate void GrazeUpdate(int _newGraze);
    public event GrazeUpdate OnGrazeUpdate;

    private void Start()
    {
        hasLevelUp_01 = false;
        hasLevelUp_02 = false;
        hasLevelUp_03 = false;

        TempLife = 3;

        TempBomb = 3;

        TempLevel = 0;
    }

    private void Update()
    {
        this.Life = Player.CurrentHP;

        this.Bomb = Player.CurrentBomb;

        UpdateLevel();

        this.Level = Player.CurrentLevel;

        if (TempLife != Life)
        {
            OnLifeUpdate?.Invoke(Life);
            TempLife = Life;
        }//检测残机数是否更新，若更新，则更新UI

        if (TempBomb != Bomb)
        {
            OnBombUpdate?.Invoke(Bomb);
            TempBomb = Bomb;
        }//检测B是否更新，若更新，则更新UI

        if (TempLevel != Level)
        {
            OnLevelUpdate?.Invoke(Level);
            TempLevel = Level;
        }//检测等级是否更新，若更新，则更新UI

    }

    public void UpdateInformation(GetInformationEventArgs _eventArgs)
    {
        if (_eventArgs.Name == "SpellCardBonus")
        {
            this.Score += _eventArgs.Value;

            OnScoreUpdate?.Invoke(this.Score);
        }

        if (_eventArgs.Name == "P_Point")
        {
            this.Score += _eventArgs.Value;

            OnScoreUpdate?.Invoke(this.Score);
        }

        if (_eventArgs.Name == "B_Point")
        {
            Player.SetBomb(_eventArgs.Value);
        }

        if (_eventArgs.Name == "Up_Point")
        {
            Player.SetHP(_eventArgs.Value);
        }

        if (_eventArgs.Name == "Enemy")
        {
            this.Score += _eventArgs.Value;

            OnScoreUpdate?.Invoke(this.Score);
        }

        if (_eventArgs.Name == "Grazing")
        {
            this.Graze += _eventArgs.Value;

            this.Score += _eventArgs.Value * 2;

            OnScoreUpdate?.Invoke(this.Score);

            OnGrazeUpdate?.Invoke(this.Graze);
        }
    }

    private void UpdateLevel()
    {
        if (this.Score >= 3000 && this.Score < 6000 && !hasLevelUp_01)
        {
            if (Player.CurrentLevel >= 1)
            {
                hasLevelUp_01 = true;
                return;
            }

            Player.SetLevel(1);
            hasLevelUp_01 = true;
        }
        if (this.Score >= 6000 && this.Score < 12000 && !hasLevelUp_02)
        {
            if (Player.CurrentLevel >= 2)
            {
                hasLevelUp_02 = true;
                return;
            }

            Player.SetLevel(2);
            hasLevelUp_02 = true;
        }
        if (this.Score >= 12000 && !hasLevelUp_03)
        {
            if (Player.CurrentLevel >= 3)
            {
                hasLevelUp_03 = true;
                return;
            }

            Player.SetLevel(3);
            hasLevelUp_03 = true;
        }
    }//为了使玩家等级不与分数强挂钩
}
