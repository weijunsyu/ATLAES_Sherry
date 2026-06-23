using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Collections;

public class VideoOptionsLogic : MonoBehaviour
{

    [Header("Runtime Data Objects")]
    [SerializeField] private UserData userData = null;

    [Header("Screen Mode Setting")]
    [SerializeField] private Button screenModeButton = null;
    [SerializeField] private TextMeshProUGUI screenModeButtonText = null;
    private FullScreenMode screenModeCache;
    private FullScreenMode currentScreenMode;
    private FullScreenMode previousScreenMode;
    private bool screenModeChanged = false;
    [Header("Target Resolution Setting")]
    [SerializeField] private TextMeshProUGUI targetResolutionText = null;
    [SerializeField] private TextMeshProUGUI resolutionText = null;
    [SerializeField] private TMP_InputField resolutionInput = null;
    [SerializeField] private Image resolutionBorder = null;
    [SerializeField] private Slider resolutionSlider = null;
    [SerializeField] private Image resolutionSliderFill = null;
    [SerializeField] private Image resolutionSliderHandle = null;
    private List<(int width, int height)> resolutionsList = new List<(int width, int height)>();
    private string prevResolutionText = "";
    private (int width, int height) targetResolutionCache;
    private (int width, int height) currentResolution;
    private (int width, int height) previousResolution;
    private bool resolutionChanged = false;
    [Header("Resolution Apply Canvas")]
    public int countdownTimerValue;
    [SerializeField] private Image alphaMask = null;
    [SerializeField] private Canvas applyResolutionPanel = null;
    [SerializeField] private TextMeshProUGUI countdownTimerText = null;
    private bool coroutineRunning = false;
    [Header("Screen Mode and Resolution Confirmation")]
    [SerializeField] private Button applyResolutionSettingsButton = null;
    [Header("VSync Setting")]
    [SerializeField] private Toggle vSyncToggle = null;
    [SerializeField] private TextMeshProUGUI vSyncToggleText = null;
    [Header("Target FPS Setting")]
    [SerializeField] private TextMeshProUGUI targetFpsText = null;
    [SerializeField] private TextMeshProUGUI fpsText = null;
    [SerializeField] private TMP_InputField fpsInput = null;
    [SerializeField] private Image fpsBorder = null;
    [SerializeField] private Slider fpsSlider = null;
    [SerializeField] private Image fpsSliderFill = null;
    [SerializeField] private Image fpsSliderHandle = null;
    private string prevFpsText = "";

    private MasterManager masterManager = null;
    private Coroutine changeResolutionPanelCoroutine;

    private void Awake()
    {
        masterManager = FindObjectOfType<MasterManager>();
        InitSettings();
    }
    public void EnableResolutionSettingsPanel()
    {
        if (screenModeChanged || resolutionChanged)
        {
            previousScreenMode = currentScreenMode;
            previousResolution = currentResolution;
            
            currentScreenMode = screenModeCache;
            currentResolution = targetResolutionCache;
            
            userData.SetScreenMode(currentScreenMode);
            userData.SetTargetResolution(currentResolution);
            
            screenModeChanged = false;
            resolutionChanged = false;

            UpdateResolutionSettings();

            userData.RunScreenMode();
        }

        EnableApplyResolutionSettings(true);

        //Start Coroutine
        ForceStartResolutionCountdownRoutine(countdownTimerValue);
    }

    private IEnumerator ResolutionCountdown(int timer)
    {
        for (int i = timer; i > 0; i--)
        {
            countdownTimerText.text = i.ToString();
            yield return new WaitForSecondsRealtime(1);
        }
        CancelResolutionSettingsInternal(false);
        coroutineRunning = false;
        // yield break; // Terminate immediate
    }
    private void ForceStartResolutionCountdownRoutine(int countdownTimerValue)
    {
        StopResolutionCountdownRoutine();
        StartResolutionCountdownRoutine(countdownTimerValue);
    }
    // Return true if successful, false if coroutine already running
    private bool StartResolutionCountdownRoutine(int countdownTimerValue)
    {
        if (coroutineRunning)
        {
            return false;
        }
        coroutineRunning = true;
        changeResolutionPanelCoroutine = StartCoroutine(ResolutionCountdown(countdownTimerValue));
        return true;
    }
    private bool StopResolutionCountdownRoutine()
    {
        if (changeResolutionPanelCoroutine != null)
        {
            StopCoroutine(changeResolutionPanelCoroutine);
        }
        
        if (coroutineRunning)
        {
            coroutineRunning = false;
            return true;
        }
        return false;
    }
    public void CancelResolutionSettings()
    {
        CancelResolutionSettingsInternal(true);
    }
    private void CancelResolutionSettingsInternal(bool endCoroutine)
    {
        currentScreenMode = previousScreenMode;
        currentResolution = previousResolution;
        screenModeCache = currentScreenMode;
        targetResolutionCache = currentResolution;
        screenModeChanged = false;
        resolutionChanged = false;

        userData.SetScreenMode(currentScreenMode);
        userData.SetTargetResolution(currentResolution);

        ResetResolutionSettingsToCurrent();

        userData.RunScreenMode();
        
        masterManager.SaveSettings();

        if (endCoroutine && changeResolutionPanelCoroutine != null)
        {
            StopResolutionCountdownRoutine();
        }
        EnableApplyResolutionSettings(false);
    }
    public void AcceptResolutionSettings()
    {
        previousScreenMode = currentScreenMode;
        previousResolution = currentResolution;

        masterManager.SaveSettings();
        applyResolutionSettingsButton.interactable = false;

        EnableApplyResolutionSettings(false);
    }
    private void EnableApplyResolutionSettings(bool value)
    {
        alphaMask.enabled = value;
        applyResolutionPanel.enabled = value;
    }
    private void ResetResolutionSettingsToCurrent()
    {
        switch (currentScreenMode)
        {
            case FullScreenMode.Windowed:
                screenModeCache = FullScreenMode.Windowed;
                resolutionInput.interactable = false;
                DisableResolutionSetting();
                screenModeButtonText.text = "Windowed";
                break;
            case FullScreenMode.FullScreenWindow:
                screenModeCache = FullScreenMode.FullScreenWindow;
                EnableResolutionSetting();
                screenModeButtonText.text = "Borderless";
                break;
            case FullScreenMode.ExclusiveFullScreen:
                screenModeCache = FullScreenMode.ExclusiveFullScreen;
                EnableResolutionSlider();
                DisableResolutionInput();
                screenModeButtonText.text = "Fullscreen";
                break;
        }

        HandleResolutionInput(ResolutionToText(currentResolution));
    }
    private bool UpdateResolutionSettings()
    {
        bool flag = false;
        if (screenModeChanged)
        {
            ColorBlock screenModeButtonColours = screenModeButton.colors;
            screenModeButtonColours.normalColor = GameConstants.DARK_CYAN;
            screenModeButtonColours.highlightedColor = GameConstants.CYAN;
            screenModeButtonColours.selectedColor = GameConstants.CYAN;
            screenModeButton.colors = screenModeButtonColours;

            flag = true;
        }
        else
        {
            ColorBlock screenModeButtonColours = screenModeButton.colors;
            screenModeButtonColours.normalColor = GameConstants.RED;
            screenModeButtonColours.highlightedColor = GameConstants.WHITE;
            screenModeButtonColours.selectedColor = GameConstants.WHITE;
            screenModeButton.colors = screenModeButtonColours;
        }

        if (resolutionChanged)
        {
            if (resolutionSlider.interactable)
            {
                resolutionSliderFill.color = GameConstants.CYAN;
            }
            
            ColorBlock resolutionInputColours = resolutionInput.colors;
            resolutionInputColours.normalColor = GameConstants.DARK_CYAN;
            resolutionInputColours.highlightedColor = GameConstants.CYAN;
            resolutionInputColours.selectedColor = GameConstants.CYAN;
            resolutionInputColours.disabledColor = GameConstants.DARK_CYAN;
            resolutionInput.colors = resolutionInputColours;

            flag = true;
        }
        else
        {
            if (resolutionSlider.interactable)
            {
                resolutionSliderFill.color = GameConstants.RED;
            }
            
            ColorBlock resolutionInputColours = resolutionInput.colors;
            resolutionInputColours.normalColor = GameConstants.RED;
            resolutionInputColours.highlightedColor = GameConstants.WHITE;
            resolutionInputColours.selectedColor = GameConstants.WHITE;
            resolutionInputColours.disabledColor = GameConstants.DARK_GREY;
            resolutionInput.colors = resolutionInputColours;
        }

        if (flag)
        {
            applyResolutionSettingsButton.interactable = true;
        }
        else
        {
            applyResolutionSettingsButton.interactable = false;
        }

        return flag;
    }
    public void CycleScreenMode()
    {
        switch (screenModeCache)
        {
            case FullScreenMode.Windowed:
                // Cycle to borderless fullscreen (FullScreenWindow)
                screenModeCache = FullScreenMode.FullScreenWindow;
                EnableResolutionSetting();
                screenModeButtonText.text = "Borderless";
                break;
            case FullScreenMode.FullScreenWindow:
                // Cycle to exclusive fullscreen (ExclusiveFullScreen)
                screenModeCache = FullScreenMode.ExclusiveFullScreen;
                EnableResolutionSlider();
                DisableResolutionInput();
                screenModeButtonText.text = "Fullscreen";
                break;
            case FullScreenMode.ExclusiveFullScreen:
                // Cycle to windowed (Windowed)
                screenModeCache = FullScreenMode.Windowed;
                resolutionInput.interactable = false;
                DisableResolutionSetting();
                screenModeButtonText.text = "Windowed";
                break; 
        }
        if (currentScreenMode != screenModeCache)
        {
            screenModeChanged = true;
        }
        else
        {
            screenModeChanged = false;
        }
        UpdateResolutionSettings();
    }
    public void ClearResolutionInputField()
    {
        prevResolutionText = resolutionText.text;
        StaticFunctions.ClearTextField(resolutionText);
    }
    public void ResetResolutionInputField()
    {
        resolutionText.text = prevResolutionText;
    }
    public void HandleResolutionSlider(float value)
    {
        UpdateResolutionList();

        (int width, int height) = DetermineResolutionValueFromSlider(value);
        resolutionText.text = ResolutionToText(width, height);
        targetResolutionCache = (width, height);

        if(currentResolution != targetResolutionCache)
        {
            resolutionChanged = true;
        }
        else
        {
            resolutionChanged = false;
        }
        UpdateResolutionSettings();
    }
    public void HandleResolutionInput(string value)
    {
        (int width, int height) = ParseResolutionInput(value);
        if (width != -1 && height != -1)
        {
            width = Mathf.Max(width, GameConstants.MIN_WINDOW_WIDTH);
            height = Mathf.Max(height, GameConstants.MIN_WINDOW_HEIGHT);

            int sliderValue = CheckResolutionMatch((width, height));
            if(sliderValue != -1)
            {
                resolutionSlider.value = sliderValue;
            }
            else
            {
                resolutionSlider.value = resolutionSlider.maxValue;
            }
            resolutionText.text = ResolutionToText(width, height);
            prevResolutionText = resolutionText.text;
            targetResolutionCache = (width, height);

            if (currentResolution != targetResolutionCache)
            {
                resolutionChanged = true;
            }
            else
            {
                resolutionChanged = false;
            }
            UpdateResolutionSettings();
        }
        resolutionInput.text = "";
    }
    private string ResolutionToText((int width, int height) resolution)
    {
        return ResolutionToText(resolution.width, resolution.height);
    }
    private string ResolutionToText(int width, int height)
    {
        return (width + "x" + height); 
    }
    private (int, int) ParseResolutionInput(string value)
    {
        string[] splitString = value.Split('x');
        if (splitString.Length == 2)
        {
            int width;
            if (int.TryParse(splitString[0], out width))
            {
                int height;
                if (int.TryParse(splitString[1], out height))
                {
                    return (width, height);
                }
            }
        }
        return (-1, -1);
    }

    private void EnableResolutionSetting()
    {
        EnableResolutionInput();
        EnableResolutionSlider();
    }
    private void DisableResolutionSetting()
    {
        DisableResolutionInput();
        DisableResolutionSlider();
    }
    private void EnableResolutionInput()
    {
        resolutionInput.interactable = true;
        resolutionBorder.color = GameConstants.WHITE;
    }
    private void DisableResolutionInput()
    {
        resolutionInput.interactable = false;
        resolutionBorder.color = GameConstants.DARK_GREY;
    }
    private void EnableResolutionSlider()
    {
        targetResolutionText.color = GameConstants.WHITE;
        resolutionSlider.interactable = true;
        resolutionSliderFill.color = GameConstants.RED;
        resolutionSliderHandle.color = GameConstants.WHITE;
    }
    private void DisableResolutionSlider()
    {
        targetResolutionText.color = GameConstants.DARK_GREY;
        resolutionSlider.interactable = false;
        resolutionSliderFill.color = GameConstants.DARK_GREY;
        resolutionSliderHandle.color = GameConstants.DARK_GREY;
    }
    private (int width, int height) DetermineResolutionValueFromSlider(float value)
    {
        return resolutionsList[(int)value];
    }
    private void InitResolutionSliderValues(List<(int width, int height)> resolutionList)
    {
        resolutionSlider.wholeNumbers = true;
        resolutionSlider.minValue = 0;
        resolutionSlider.maxValue = resolutionList.Count - 1;
    }
    public void ToggleVSync(bool value)
    {
        StaticFunctions.ToggleTextYesNo(vSyncToggleText, value);
        userData.SetVSync(value);
        userData.RunVSync();
        masterManager.SaveSettings();

        if (value)
        {
            DisableFpsSetting();
        }
        else
        {
            EnableFpsSetting();
        }
    }
    public void ClearFpsInputField()
    {
        prevFpsText = fpsText.text;
        StaticFunctions.ClearTextField(fpsText);
    }
    public void ResetFpsInputField()
    {
        fpsText.text = prevFpsText;
    }
    public void HandleFpsSlider(float value)
    {
        int trueValue = DetermineFpsValueFromSlider(value);
        if (trueValue == GameConstants.FPS_5)
        {
            fpsText.text = "Unlimited";
        }
        else
        {
            fpsText.text = trueValue.ToString();
        }
        userData.SetTargetFPS(trueValue);
        userData.RunTargetFPS();
        masterManager.SaveSettings();
    }
    public void HandleFpsInput(string value)
    {
        int trueValue;
        if (int.TryParse(value, out trueValue))
        {
            trueValue = Mathf.Clamp(trueValue, GameConstants.BASE_FPS, GameConstants.MAX_FPS);
            fpsSlider.value = RoundFpsToSliderValue(trueValue);
            fpsText.text = trueValue.ToString();
            prevFpsText = fpsText.text;
            userData.SetTargetFPS(trueValue);
            userData.RunTargetFPS();
            masterManager.SaveSettings();
        }
        fpsInput.text = "";
    }

    private void EnableFpsSetting()
    {
        targetFpsText.color = GameConstants.WHITE;
        fpsSlider.interactable = true;
        fpsSliderFill.color = GameConstants.RED;
        fpsSliderHandle.color = GameConstants.WHITE;
        fpsInput.interactable = true;
        fpsBorder.color = GameConstants.WHITE;
    }
    private void DisableFpsSetting()
    {
        targetFpsText.color = GameConstants.DARK_GREY;
        fpsSlider.interactable = false;
        fpsSliderFill.color = GameConstants.DARK_GREY;
        fpsSliderHandle.color = GameConstants.DARK_GREY;
        fpsInput.interactable = false;
        fpsBorder.color = GameConstants.DARK_GREY;
    }
    private int DetermineFpsValueFromSlider(float value)
    {
        switch (value)
        {
            case 0:
                return GameConstants.FPS_0;
            case 1:
                return GameConstants.FPS_1;
            case 2:
                return GameConstants.FPS_2;
            case 3:
                return GameConstants.FPS_3;
            case 4:
                return GameConstants.FPS_4;
            case 5:
                return GameConstants.FPS_5;
            default:
                return GameConstants.FPS_5;
        }
    }
    private float RoundFpsToSliderValue(int fps)
    {
        int interValue_1 = ((GameConstants.FPS_1 - GameConstants.FPS_0) / 2) + GameConstants.FPS_0;
        int interValue_2 = ((GameConstants.FPS_2 - GameConstants.FPS_1) / 2) + GameConstants.FPS_1;
        int interValue_3 = ((GameConstants.FPS_3 - GameConstants.FPS_2) / 2) + GameConstants.FPS_2;
        int interValue_4 = ((GameConstants.FPS_4 - GameConstants.FPS_3) / 2) + GameConstants.FPS_3;

        if (fps < 0) // fps = -1, slider = 5
        {
            return fpsSlider.maxValue;
        }
        else if (fps < interValue_1) // 0 <= fps < ((120-60)/2) + 60 = 90, slider = 0
        {
            return fpsSlider.minValue;
        }
        else if (fps < interValue_2) // 90 <= fps < 132, slider = 1
        {
            return fpsSlider.minValue + 1;
        }
        else if (fps < interValue_3) // 132 <= fps < 192, slider = 2
        {
            return fpsSlider.minValue + 2;
        }
        else if (fps < interValue_4) // 192 <= fps < 300, slider = 3
        {
            return fpsSlider.minValue + 3;
        }
        else if (fps <= GameConstants.FPS_4) // 300 <= fps <= 360, slider = 4 
        {
            return fpsSlider.minValue + 4;
        }
        else // Should never occur
        {
            Debug.LogError("FPS Slider entered else block in RoundFpsToSliderValue function (VideoOptionsLogic.cs)");
            return fpsSlider.maxValue;
        }
    }
    private void UpdateResolutionList()
    {
        resolutionsList = userData.GetNativeResolutionList();
        InitResolutionSliderValues(resolutionsList);
    }


    public void InitSettings()
    {
        coroutineRunning = false;

        resolutionsList = userData.GetNativeResolutionList();
        InitResolutionSliderValues(resolutionsList);

        fpsSlider.minValue = 0;
        fpsSlider.maxValue = GameConstants.NUM_DISCRETE_FPS_VALUES - 1;

        previousScreenMode = currentScreenMode = screenModeCache = userData.GetScreenMode();
        previousResolution = currentResolution = targetResolutionCache = userData.GetTargetResolution();
        screenModeChanged = false;
        resolutionChanged = false;
        
        switch (currentScreenMode)
        {
            case FullScreenMode.Windowed:
                screenModeButtonText.text = "Windowed";
                DisableResolutionSetting();
                break;
            case FullScreenMode.FullScreenWindow:
                screenModeButtonText.text = "Borderless";
                EnableResolutionSetting();
                break;
            case FullScreenMode.ExclusiveFullScreen:
                screenModeButtonText.text = "Fullscreen";
                EnableResolutionSlider();
                DisableResolutionInput();
                break;
        }
        int sliderValue = CheckResolutionMatch(currentResolution);
        if (sliderValue != -1)
        {
            resolutionSlider.value = sliderValue;
        }
        else
        {
            resolutionSlider.value = resolutionSlider.maxValue;
        }
        resolutionText.text = ResolutionToText(currentResolution);
        UpdateResolutionSettings();
        applyResolutionSettingsButton.interactable = false;

        if (userData.GetVSync())
        {
            vSyncToggle.isOn = true;
            vSyncToggleText.text = "YES";
            DisableFpsSetting();
        }
        else
        {
            vSyncToggle.isOn = false;
            vSyncToggleText.text = "NO";
            EnableFpsSetting();
        }

        int fps = userData.GetTargetFPS();
        if (fps == -1) // FPS is unlimited
        {
            fpsText.text = "Unlimited";
            fpsSlider.value = fpsSlider.maxValue;
        }
        else
        {
            fpsText.text = fps.ToString();
            fpsSlider.value = RoundFpsToSliderValue(fps);
        }
    }
    private int CheckResolutionMatch((int width, int height) targetRes)
    {
        List<(int width, int height)> resolutionsList = userData.GetNativeResolutionList();

        for(int i = 0; i < resolutionsList.Count; i++)
        {
            if (targetRes.width == resolutionsList[i].width && 
                targetRes.height == resolutionsList[i].height)
            {
                return i;
            }
        }

        return -1;
    }
}
