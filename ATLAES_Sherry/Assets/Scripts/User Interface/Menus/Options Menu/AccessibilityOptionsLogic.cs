using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AccessibilityOptionsLogic : MonoBehaviour
{
    private const int CONTRAST_SLIDER_MIN = 0;
    private const int CONTRAST_SLIDER_MAX = 10;
    private const int CONTRAST_SLIDER_STEP_FACTOR = 10;
    private const int ALPHA_MAX = 255;

    [SerializeField] private UserData userData = null;

    [Header("UI Contrast Setting")]
    [SerializeField] private TextMeshProUGUI uiContrastText = null;
    [SerializeField] private Slider uiContrastSlider = null;
    [Header("Gameplay Contrast Setting")]
    [SerializeField] private TextMeshProUGUI gameplayContrastText = null;
    [SerializeField] private Slider gameplayContrastSlider = null;
    [Header("Checkpoints Setting")]
    [SerializeField] private Toggle checkpointsToggle = null;
    [SerializeField] private TextMeshProUGUI checkpointsToggleText = null;
    [Header("Easy Mode Setting")]
    [SerializeField] private Toggle easyModeToggle = null;
    [SerializeField] private TextMeshProUGUI easyModeToggleText = null;
    [Header("Dynamic Lights Setting")]
    [SerializeField] private Toggle dynamicLightsToggle = null;
    [SerializeField] private TextMeshProUGUI dynamicLightsToggleText = null;

    private MasterManager masterManager = null;

    private void Awake()
    {
        masterManager = FindObjectOfType<MasterManager>();
        InitSettings();
    }

    public void SetUIContrast(float sliderValue)
    {
        byte alphaValue = ConvertSliderToAlphaValue(sliderValue);
        userData.SetUIAlphaMask(alphaValue);
        uiContrastText.text = ConvertPercentToStringContrast(ConvertAlphaValueToPercent(alphaValue));
        masterManager.SaveSettings();
    }
    public void SetGameplayContrast(float sliderValue)
    {
        byte alphaValue = ConvertSliderToAlphaValue(sliderValue);
        userData.SetGameplayAlphaMask(alphaValue);
        gameplayContrastText.text = ConvertPercentToStringContrast(ConvertAlphaValueToPercent(alphaValue));
        masterManager.SaveSettings();
    }
    public void ToggleCheckpoints(bool value)
    {
        StaticFunctions.ToggleTextYesNo(checkpointsToggleText, value);
        userData.SetCheckpoints(value);
        masterManager.SaveSettings();
    }
    public void ToggleEasyMode(bool value)
    {
        StaticFunctions.ToggleTextYesNo(easyModeToggleText, value);
        userData.SetEasyMode(value);
        masterManager.SaveSettings();
    }
    public void ToggleDynamicLights(bool value)
    {
        StaticFunctions.ToggleTextYesNo(dynamicLightsToggleText, value);
        userData.SetDynamicLights(value);
        masterManager.SaveSettings();
    }

    public void InitSettings()
    {
        uiContrastSlider.minValue = CONTRAST_SLIDER_MIN;
        uiContrastSlider.maxValue = CONTRAST_SLIDER_MAX;
        byte uiAlphaValue = userData.GetUIAlphaMask();
        int uiPercentValue = ConvertAlphaValueToPercent(uiAlphaValue);
        uiContrastText.text = ConvertPercentToStringContrast(uiPercentValue);
        uiContrastSlider.value = ConvertPercentToSliderValue(uiPercentValue);

        gameplayContrastSlider.minValue = CONTRAST_SLIDER_MIN;
        gameplayContrastSlider.maxValue = CONTRAST_SLIDER_MAX;
        byte gameplayAlphaValue = userData.GetGameplayAlphaMask();
        int gameplayPercentValue = ConvertAlphaValueToPercent(gameplayAlphaValue);
        gameplayContrastText.text = ConvertPercentToStringContrast(gameplayPercentValue);
        gameplayContrastSlider.value = ConvertPercentToSliderValue(gameplayPercentValue);

        checkpointsToggle.isOn = userData.GetCheckpoints();
        StaticFunctions.ToggleTextYesNo(checkpointsToggleText, userData.GetCheckpoints());

        easyModeToggle.isOn = userData.GetEasyMode();
        StaticFunctions.ToggleTextYesNo(easyModeToggleText, userData.GetEasyMode());

        dynamicLightsToggle.isOn = userData.GetDynamicLights();
        StaticFunctions.ToggleTextYesNo(dynamicLightsToggleText, userData.GetDynamicLights());
    }
    private byte ConvertSliderToAlphaValue(float sliderValue)
    {
        return ConvertPercentToAlphaValue(ConvertSliderToPercent(sliderValue));
    }
    private int ConvertAlphaValueToPercent(byte alphaValue)
    {
        return Mathf.RoundToInt((float)alphaValue / ALPHA_MAX * 100);
    }
    private float ConvertPercentToSliderValue(int percent)
    {
        return percent / CONTRAST_SLIDER_STEP_FACTOR;
    }
    private int ConvertSliderToPercent(float sliderValue)
    {
        return (int)(sliderValue * CONTRAST_SLIDER_STEP_FACTOR);
    }
    private byte ConvertPercentToAlphaValue(int percent)
    {
        float factor = percent / 100f;
        return (byte)(ALPHA_MAX * factor);
    }

    private string ConvertPercentToStringContrast(float value)
    {
        if (value == 0)
        {
            return "OFF";
        }
        else if (value == 100)
        {
            return "MAX";
        }
        return value.ToString() + "%";
    }
}
