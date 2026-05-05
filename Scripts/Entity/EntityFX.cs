using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class EntityFX : MonoBehaviour
{
    private SpriteRenderer sr;

    private float r;
    private float g;
    private float b;

    private float a;

    private Color DefaultColor;
    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        
        r = sr.color.r;
        g = sr.color.g;
        b = sr.color.b;
        a = sr.color.a;

        DefaultColor = sr.color;
    }

    public void PlayUnhitFx(float _duration)
    {
        InvokeRepeating("UnhitFx", 0, 0.05f);
        Invoke("CancelPlayUnhitFx", _duration);
    }
    private void UnhitFx()
    {
        if (sr.enabled == true)
        {
            sr.enabled = false;
        }
        else
        {
            sr.enabled = true;
        }
    }//暂时就叫这个吧。。。什么b名字。。。
    private void CancelPlayUnhitFx()
    {
        CancelInvoke();
        sr.enabled = true;
    }


    public void PlayDieFx(float _duration)
    {
        DieFx();
        Invoke("CancelPlayDieFx", _duration);
    }
    private void DieFx()
    {
        float _alpha = sr.color.a;
        float _x = transform.localScale.x;
        float _y = transform.localScale.y;

        _alpha -= Time.deltaTime;
        _x -= Time.deltaTime;
        _y += Time.deltaTime;

        if (_alpha < 0)
        {
            _alpha = 0;
        }
        if (_x < 0)
        { 
            _x = 0;
        }
        if (_y > 2)
        {
            _y = 2;
        }

        sr.color = new Color(r, g, b, _alpha);

        transform.localScale = new Vector3(_x, _y, 1);
    }
    private void CancelPlayDieFx()
    {
        sr.color = new Color(r, g, b, a);

        sr.transform.localScale = new Vector3(1, 1, 1);
    } 
}
