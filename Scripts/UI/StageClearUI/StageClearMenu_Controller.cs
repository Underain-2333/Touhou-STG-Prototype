using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public class StageClearMenu_Controller : MonoBehaviour
{
    [SerializeField] Button FirstButton;

    public bool isStageClear { get; private set; }

    public static StageClearMenu_Controller Instance { get; private set; }

    [SerializeField] Loading_Manager LoadingManager;

    private AudioSource[] Audios;

    [SerializeField] private TextMeshProUGUI QuitToMainMenuText;

    [SerializeField] private PlayerInput PlayerInput;
    [SerializeField] private GameObject StageClearMenu;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnEnable()
    {
        Audios = GetComponents<AudioSource>();

        Event_Bus.OnStageClear += TriggerStageClear;

        StageClearMenu.SetActive(false);
    }

    private void OnDisable()
    {
        Event_Bus.OnStageClear -= TriggerStageClear;
    }

    private void TriggerStageClear(bool _bool)
    {
        isStageClear = true;
        StageClearMenu.SetActive(true);
        SetUINavigationFocus();

        Time.timeScale = 0;

        if (Event_Bus.Instance != null)
        {
            Event_Bus.Instance.NotifyGamePaused(true);
        }

        PlayerInput.SwitchCurrentActionMap("UI");
    }

    private void SetUINavigationFocus()
    {
        EventSystem _eventSystem = EventSystem.current;
        if (_eventSystem == null)
        {
            GameObject _esObj = new GameObject("EventSystem");
            _eventSystem = _esObj.AddComponent<EventSystem>();
            _esObj.AddComponent<InputSystemUIInputModule>();
        }

        if (FirstButton != null && FirstButton.gameObject.activeInHierarchy)
        {
            _eventSystem.SetSelectedGameObject(FirstButton.gameObject);
        }
        else
        {
            StartCoroutine(WaitForButton());
        }
    }

    private IEnumerator WaitForButton()
    {
        yield return null;
        if (FirstButton != null)
        {
            EventSystem.current.SetSelectedGameObject(FirstButton.gameObject);
        }

        yield break;
    }

    public void OnQuitToMainMenuButtonClick()
    {
        StartCoroutine(PlayQuitToMainMenuFX());
    }

    private IEnumerator PlayQuitToMainMenuFX()
    {
        Audios[0].Play();

        for (int i = 0; i < 10; i++)
        {
            QuitToMainMenuText.enabled = false;
            yield return new WaitForSecondsRealtime(0.05f);
            QuitToMainMenuText.enabled = true;
            yield return new WaitForSecondsRealtime(0.05f);
        }

        LoadingManager.StartLoading("MainMenu");

        Time.timeScale = 1;

        yield break;
    }
}
