using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public class GameOverMenu_Controller : MonoBehaviour
{
    [SerializeField] Button FirstButton;

    public bool isGameOver { get; private set; }

    public static GameOverMenu_Controller Instance {  get; private set; }

    [SerializeField] Loading_Manager LoadingManager;

    private AudioSource[] Audios;

    [SerializeField] private TextMeshProUGUI RestartText;

    [SerializeField] private PlayerInput PlayerInput;
    [SerializeField] private GameObject GameOverMenu;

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

        Event_Bus.OnGameOver += TriggerGameOver;

        GameOverMenu.SetActive(false);
    }

    private void OnDisable()
    {
        Event_Bus.OnGameOver -= TriggerGameOver;
    }

    private void TriggerGameOver(bool _bool)
    {
        isGameOver = true;
        GameOverMenu.SetActive(true);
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

    public void OnReStartButtonClick()
    {
        ResetGameState();

        StartCoroutine(PlayRestartFX());
    }

    private void ResetGameState()
    {
        isGameOver = false;

        PlayerInput _playerInput = FindObjectOfType<PlayerInput>();

        if (_playerInput != null) 
        {
            _playerInput.SwitchCurrentActionMap("Player");
        }

        if (GameOverMenu != null)
        {
            GameOverMenu.SetActive(false);
        }
    }

    private IEnumerator PlayRestartFX()
    {
        Audios[0].Play();

        for (int i = 0; i < 10; i++)
        {
            RestartText.enabled = false;
            yield return new WaitForSecondsRealtime(0.05f);
            RestartText.enabled = true;
            yield return new WaitForSecondsRealtime(0.05f);
        }

        LoadingManager.StartLoading("GamingScene");

        Time.timeScale = 1;

        yield break;
    }

}
