using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu_Controller : MonoBehaviour
{
    [SerializeField] private Button FirstButton;
    public static PauseMenu_Controller Instance { get; private set; }

    [SerializeField] private Loading_Manager LoadingManager;

    private AudioSource[] Audios;

    [SerializeField] private TextMeshProUGUI ContinueText;
    [SerializeField] private TextMeshProUGUI RestartText;
    [SerializeField] private TextMeshProUGUI QuitToMainMenuText;

    [SerializeField] private PlayerInput PlayerInput;
    [SerializeField] private GameObject PauseMenu;

    private InputAction PauseAction;
    private bool isPaused;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Audios = GetComponents<AudioSource>();

        PauseAction = PlayerInput.actions.FindAction("Pause", true);
    }

    private void OnEnable()
    {
        PauseAction.Enable();
        PauseAction.performed += OnPausePerformed;
        PlayerInput.SwitchCurrentActionMap("Player");
    }

    private void OnDisable()
    {
        PauseAction.performed -= OnPausePerformed;
    }

    private void OnPausePerformed(InputAction.CallbackContext _context)
    {
        TogglePause();
    }

    public void TogglePause()
    {
        if (GameOverMenu_Controller.Instance.isGameOver == true)
        {
            return;
        }

        isPaused = !isPaused;


        if (isPaused)
        {
            Audios[0].Play();

            if (Event_Bus.Instance != null)
            {
                Event_Bus.Instance.NotifyGamePaused(true);
            }

            PauseMenu.SetActive(true);

            SetUINavigationFocus();
            
            PlayerInput.SwitchCurrentActionMap("UI");

            Time.timeScale = 0;
        }
    }

    public void OnContinueButtonClick()
    {
        StartCoroutine(PlayContinueFX());
    }

    public void OnReStartButtonClick()
    {
        StartCoroutine(PlayRestartFX());
    }

    public void OnQuitToMainMenuButtonClick()
    {
        StartCoroutine(PlayQuitToMainMenuFX());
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


    private IEnumerator PlayContinueFX()
    {
        Audios[1].Play();

        for (int i = 0; i < 10; i++)
        {
            ContinueText.enabled = false;
            yield return new WaitForSecondsRealtime(0.05f);
            ContinueText.enabled = true;
            yield return new WaitForSecondsRealtime(0.05f);
        }

        if (Event_Bus.Instance != null)
        {
            Event_Bus.Instance.NotifyGamePaused(false);
        }

        PlayerInput.SwitchCurrentActionMap("Player");

        PauseMenu.SetActive(false);

        Time.timeScale = 1;

        yield break;
    }

    private IEnumerator PlayRestartFX()
    {
        Audios[1].Play();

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

    private IEnumerator PlayQuitToMainMenuFX()
    {
        Audios[1].Play();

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
