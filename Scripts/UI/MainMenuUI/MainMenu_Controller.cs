using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu_Controller : MonoBehaviour
{
    [SerializeField] private Loading_Manager LoadingManager;

    [SerializeField] private TextMeshProUGUI StartText;
    [SerializeField] private TextMeshProUGUI SettingsText;
    [SerializeField] private TextMeshProUGUI QuitText;

    private AudioSource Audio;

    private void Start()
    {
        Audio = GetComponent<AudioSource>();
    }

    public void OnStartButtonClick()
    {
        StartCoroutine(PlayStartFX());
    }

    public void OnSettingsButtonClick()
    {
        StartCoroutine(PlaySettingsFX());
    }

    public void OnQuitButtonClick()
    {
        StartCoroutine(PlayQuitFX());
    }

    private IEnumerator PlayStartFX()
    {
        Audio.Play();

        for (int i = 0; i < 10; i++)
        {
            StartText.enabled = false;
            yield return new WaitForSeconds(0.05f);
            StartText.enabled = true;
            yield return new WaitForSeconds(0.05f);
        }

        LoadingManager.StartLoading("GamingScene");

        yield break;
    }

    private IEnumerator PlaySettingsFX()
    {
        Audio.Play();

        for (int i = 0; i < 10; i++)
        {
            SettingsText.enabled = false;
            yield return new WaitForSeconds(0.05f);
            SettingsText.enabled = true;
            yield return new WaitForSeconds(0.05f);
        }

        GameObject.Find("SettingsPanel").SetActive(true);

        yield break;
    }

    private IEnumerator PlayQuitFX()
    {
        Audio.Play();

        for (int i = 0; i < 10; i++)
        {
            QuitText.enabled = false;
            yield return new WaitForSeconds(0.05f);
            QuitText.enabled = true;
            yield return new WaitForSeconds(0.05f);
        }

        Application.Quit();

        yield break;
    }
}
