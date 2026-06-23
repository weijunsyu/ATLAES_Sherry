using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GeneralOptionsLogic : MonoBehaviour
{
    [SerializeField] private UserData userData = null;

    [Header("Utility Overlay Setting")]
    [SerializeField] private Toggle utilityOverlayToggle = null;
    [SerializeField] private TextMeshProUGUI utilityOverlayToggleText = null;
    [Header("Game Timer Setting")]
    [SerializeField] private Toggle gameTimerToggle = null;
    [SerializeField] private TextMeshProUGUI gameTimerToggleText = null;
    [Header("Skip All Cutscenes Setting")]
    [SerializeField] private Toggle skipCutscenesToggle = null;
    [SerializeField] private TextMeshProUGUI skipCutscenesToggleText = null;
    [Header("Countdown Timer Setting")]
    [SerializeField] private Toggle countdownTimerToggle = null;
    [SerializeField] private TextMeshProUGUI countdownTimerToggleText = null;

    private MasterManager masterManager = null;

    private void Awake()
    {
        masterManager = FindObjectOfType<MasterManager>();
        InitSettings();
    }

    public void ToggleUtilityOverlay(bool value)
    {
        StaticFunctions.ToggleTextYesNo(utilityOverlayToggleText, value);
        userData.SetUtilityOverlayOn(value);
        masterManager.ToggleUtilityOverlay(value);
        masterManager.SaveSettings();
    }
    public void GameTimerToggle(bool value)
    {
        StaticFunctions.ToggleTextYesNo(gameTimerToggleText, value);
        userData.SetGameTimer(value);
        masterManager.SaveSettings();
    }
    public void SkipCutscenesToggle(bool value)
    {
        StaticFunctions.ToggleTextYesNo(skipCutscenesToggleText, value);
        userData.SetSkipCutscenes(value);
        masterManager.SaveSettings();
    }
    public void CountdownTimerToggle(bool value)
    {
        StaticFunctions.ToggleTextYesNo(countdownTimerToggleText, value);
        userData.SetCountdownTimer(value);
        masterManager.SaveSettings();
    }

    public void InitSettings()
    {
        utilityOverlayToggle.isOn = userData.GetUtilityOverlayOn();
        StaticFunctions.ToggleTextYesNo(utilityOverlayToggleText,
                                        userData.GetUtilityOverlayOn());

        gameTimerToggle.isOn = userData.GetGameTimer();
        StaticFunctions.ToggleTextYesNo(gameTimerToggleText,
                                        userData.GetGameTimer());

        skipCutscenesToggle.isOn = userData.GetSkipCutscenes();
        StaticFunctions.ToggleTextYesNo(skipCutscenesToggleText,
                                        userData.GetSkipCutscenes());

        countdownTimerToggle.isOn = userData.GetCountdownTimer();
        StaticFunctions.ToggleTextYesNo(countdownTimerToggleText,
                                        userData.GetCountdownTimer());
    }
}
