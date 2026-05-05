using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class IntroUI : MonoBehaviour
{
    [SerializeField] private float ShowTimer;

    [SerializeField] private GameObject Text;

    private void Awake()
    {
        
    }

    private void Update()
    {
        ShowTimer -= Time.deltaTime;

        if (ShowTimer < 0)
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}
