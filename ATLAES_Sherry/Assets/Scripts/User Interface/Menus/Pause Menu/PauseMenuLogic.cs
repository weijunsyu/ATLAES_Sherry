using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class PauseMenuLogic : MonoBehaviour
{
    [SerializeField] private UserData userData = null;
    //[SerializeField] private SceneLoaderRef sceneLoaderRef = null;
    [SerializeField] private Canvas pauseMenu = null;
    [SerializeField] private Canvas comboCanvas = null;
    [SerializeField] private Canvas optionsCanvas = null;
    [Header("Countdown Panel")]
    [SerializeField] private Canvas countdownPanel = null;
    [SerializeField] private TextMeshProUGUI countdownTimerText = null;

    //private PauseOptionsMenuLogic optionsLogic = null;
    private SceneLoader sceneLoader = null;


    // Event System:
    public delegate void ResumeDelegate(object sender);
    public static event ResumeDelegate OnResumeEvent;


    private void Awake()
    {
        sceneLoader = FindObjectOfType<MasterManager>().GetComponentInChildren<SceneLoader>();
        //optionsLogic = optionsCanvas.GetComponent<PauseOptionsMenuLogic>();

        DisableAllPanels();
    }
    private void OnEnable()
    {
        PlayerInputController.OnPauseClickEvent += HandlePauseInput;
    }
    private void OnDisable()
    {
        PlayerInputController.OnPauseClickEvent -= HandlePauseInput;
    }

    // Class Functions:
    private void HandlePauseInput(object sender)
    {
        Pause();
    }


    public void Resume()
    {
        if (userData.GetCountdownTimer())
        {
            StartCoroutine(CountdownResume());
        }
        else
        {
            ResumeAction();
        }
    }
    public void Pause()
    {
        EnablePauseMenu();
        Time.timeScale = 0f;
    }
    public void EnablePauseMenu()
    {
        DisableAllPanels();
        pauseMenu.enabled = true;
    }
    public void EnableCombosMenu()
    {
        DisableAllPanels();
        comboCanvas.enabled = true;
    }
    public void EnableOptionsMenu()
    {
        DisableAllPanels();
        optionsCanvas.enabled = true;
        //optionsLogic.EnableGeneral();
    }
    public void QuitToMainMenu()
    {
        DisableAllPanels();
        ResumeAction();
        sceneLoader.LoadSceneByIndex(0);
    }


    private void DisableAllPanels()
    {
        pauseMenu.enabled = false;
        comboCanvas.enabled = false;
        optionsCanvas.enabled = false;
        countdownPanel.enabled = false;
    }
    private void ResumeAction()
    {
        DisableAllPanels();
        Time.timeScale = 1f;
        if (OnResumeEvent != null)
        {
            OnResumeEvent(this);
        }
    }

    private IEnumerator CountdownResume()
    {
        DisableAllPanels();
        countdownPanel.enabled = true;
        countdownTimerText.enabled = true;
        for (int i = GameConstants.COUNTDOWN_TIME_IN_SECONDS; i > 0; i--)
        {
            countdownTimerText.text = i.ToString();
            yield return new WaitForSecondsRealtime(1);
        }
        ResumeAction();
    }
}
