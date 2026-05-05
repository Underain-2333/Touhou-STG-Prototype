using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class SC_04_Collider : MonoBehaviour
{
    //***************此类用于控制Boss_01符卡4的弹幕变化***************//
    public float Rotation;

    public float AngularVelocity;

    public bool canRotate = false;

    private float CurrentAngle;

    private void Start()
    {
        CurrentAngle = Rotation;
    }

    void Update()
    {
        if (canRotate)
        {
            UpdateAngle();
            transform.localRotation = Quaternion.Euler(0, 0, CurrentAngle);
        }
    }

    private void UpdateAngle()
    {
        CurrentAngle = CurrentAngle + AngularVelocity * Time.deltaTime;
        CurrentAngle = CheckMaxAngle(CurrentAngle);
    }

    private float CheckMaxAngle(float _currentAngle)
    {
        if (Mathf.Abs(_currentAngle) > 720f)
        {
            _currentAngle -= Mathf.Sign(_currentAngle) * 360f;
            return _currentAngle;
        }
        return _currentAngle;
    }
}
