using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

[CreateAssetMenu(menuName = "Scriptable Objects/User Data")]
public class UserData : ScriptableObject
{
    [System.Serializable]
    public struct BindingSerializable //For key bindings (custom input options/controls)
    {
        public string id;
        public string path;

        public BindingSerializable(string bindingId, string bindingPath)
        {
            id = bindingId;
            path = bindingPath;
        }
    }

    // User Data
    private FullScreenMode screenMode = FullScreenMode.Windowed;
    private (int width, int height) targetResolution = (GameConstants.DEFAULT_WINDOW_WIDTH, GameConstants.DEFAULT_WINDOW_HEIGHT);
    private int windowWidth = GameConstants.DEFAULT_WINDOW_WIDTH;
    private int windowHeight = GameConstants.DEFAULT_WINDOW_HEIGHT;
    private bool utilityOverlayOn = false;
    private int vSync = 1; // 1 is on, 0 is off (0, 1, 2, 3, 4 are all valid values)
    private int targetFPS = -1; // Where -1 is unlimited (setting is ignored if vSync != 0)
    private byte uiAlphaMask = 0; // Value between 0 and 255 denoting the alpha value
    private byte gameplayAlphaMask = 0;
    private float masterVolume = GameConstants.DEFAULT_MASTER_VOLUME;
    private float musicVolume = GameConstants.DEFAULT_MUSIC_VOLUME;
    private float effectsVolume = GameConstants.DEFAULT_EFFECTS_VOLUME;
    private bool gameTimer = false;
    private bool skipCutscenes = false;
    private bool countdownTimer = false;
    private bool customBindingsGamepad = false;
    private bool checkpoints = false;
    private bool easyMode = false;
    private bool dynamicLights = true;
    private List<BindingSerializable> keyboardBindingList = null;
    private List<BindingSerializable> gamepadBindingList = null;
    private List<BindingSerializable> playerTwoBindingList = null;

    // Class Functions:
    public void LoadData(SettingsData settings)
    {
        // User Data
        SetScreenMode(settings.screenMode);
        SetTargetResolution(settings.targetResolution);
        SetWindowWidth(settings.windowWidth);
        SetWindowHeight(settings.windowHeight);
        SetUtilityOverlayOn(settings.utilityOverlayOn);
        SetVSync(settings.vSync);
        SetTargetFPS(settings.targetFPS);
        SetUIAlphaMask(settings.uiAlphaMask);
        SetGameplayAlphaMask(settings.gameplayAlphaMask);
        SetMasterVolume(settings.masterVolume);
        SetMusicVolume(settings.musicVolume);
        SetEffectsVolume(settings.effectsVolume);
        SetGameTimer(settings.gameTimer);
        SetSkipCutscenes(settings.skipCutscenes);
        SetCountdownTimer(settings.countdownTimer);
        SetCheckpoints(settings.checkpoints);
        SetEasyMode(settings.easyMode);
        SetDynamicLights(settings.dynamicLights);

        //this.SetKeyboardBindingList(settings.keyboardBindingList);
        //this.SetGamepadBindingList(settings.gamepadBindingList);
        //this.SetPlayerTwoBindingList(settings.playerTwoBindingList);
    }
    public bool GetCheckpoints()
    {
        return checkpoints;
    }
    public void SetCheckpoints(bool value)
    {
        checkpoints = value;
    }
    public bool GetEasyMode()
    {
        return easyMode;
    }
    public bool GetDynamicLights()
    {
        return dynamicLights;
    }
    public void SetEasyMode(bool value)
    {
        easyMode = value;
    }

    // Returns true if value to be set is differnt from existing value, false otherwise
    public bool SetDynamicLights(bool value)
    {
        if (dynamicLights == value)
        {
            return false;
        }
        dynamicLights = value;
        return true;
    }
    public bool ToggleDynamicLights()
    {
        dynamicLights = !dynamicLights;
        return dynamicLights;
    }
    public void CheckInvalidResolutionSettings()
    {
        switch (screenMode)
        {
            case FullScreenMode.Windowed:
                SetTargetResolution(GetMaxNativeResolution());
                if (windowWidth < GameConstants.MIN_WINDOW_WIDTH)
                {
                    windowWidth = GameConstants.MIN_WINDOW_WIDTH;
                }
                if (windowHeight < GameConstants.MIN_WINDOW_HEIGHT)
                {
                    windowHeight = GameConstants.MIN_WINDOW_HEIGHT;
                }
                break;
            case FullScreenMode.FullScreenWindow:
                if (targetResolution.width < GameConstants.MIN_WINDOW_WIDTH)
                {
                    targetResolution.width = GameConstants.MIN_WINDOW_WIDTH;
                }
                if (targetResolution.height < GameConstants.MIN_WINDOW_HEIGHT)
                {
                    targetResolution.height = GameConstants.MIN_WINDOW_HEIGHT;
                }
                break;
            case FullScreenMode.ExclusiveFullScreen:
                if (targetResolution.width < GameConstants.MIN_WINDOW_WIDTH)
                {
                    targetResolution.width = GameConstants.MIN_WINDOW_WIDTH;
                }
                if (targetResolution.height < GameConstants.MIN_WINDOW_HEIGHT)
                {
                    targetResolution.height = GameConstants.MIN_WINDOW_HEIGHT;
                }
                break;
        }
    }
    public void ResetAllUserData(InputActionAsset inputAsset)
    {
        (int width, int height) windowRes = GetSecondNativeResolution();

        SetScreenMode(FullScreenMode.FullScreenWindow);
        SetTargetResolution(GetMaxNativeResolution());
        SetWindowWidth(windowRes.width);
        SetWindowHeight(windowRes.height);
        SetUtilityOverlayOn(false);
        SetVSync(true);
        SetTargetFPS(GameConstants.BASE_FPS);
        SetUIAlphaMask(0);
        SetGameplayAlphaMask(0);
        SetMasterVolume(GameConstants.DEFAULT_MASTER_VOLUME);
        SetMusicVolume(GameConstants.DEFAULT_MUSIC_VOLUME);
        SetEffectsVolume(GameConstants.DEFAULT_EFFECTS_VOLUME);
        SetGameTimer(false);
        SetSkipCutscenes(false);
        SetCountdownTimer(false);
        SetCheckpoints(false);
        SetEasyMode(false);
        SetDynamicLights(true);
        ResetAllKeybinds(inputAsset);
    }
    public void RunAllUserData()
    {
        RunVSync();
        RunTargetFPS();
        RunScreenMode();
    }
    public void ResetAllKeybinds(InputActionAsset inputAsset)
    {
        InputActionMap keyboardMap = inputAsset.FindActionMap("Keyboard");
        InputActionMap gamepadMap = inputAsset.FindActionMap("Gamepad");
        InputActionMap playerTwoMap = inputAsset.FindActionMap("PlayerTwo");

        ResetKeyboardBinds(keyboardMap);
        ResetGamepadBinds(gamepadMap);
        ResetPlayerTwoBinds(playerTwoMap);
    }
    public void ResetKeyboardBinds(InputActionMap inputMap)
    {
        inputMap.RemoveAllBindingOverrides();
        keyboardBindingList = null;
    }
    public void ResetGamepadBinds(InputActionMap inputMap)
    {
        inputMap.RemoveAllBindingOverrides();
        customBindingsGamepad = false;
        gamepadBindingList = null;
    }
    public void ResetPlayerTwoBinds(InputActionMap inputMap)
    {
        inputMap.RemoveAllBindingOverrides();
        playerTwoBindingList = null;
    }
    // Return true if custom keybinds have been made, false otherwise
    public bool GetKeyboardBindingList(out List<BindingSerializable> bindingList)
    {
        if (keyboardBindingList == null)
        {
            bindingList = null;
            return false;
        }
        else
        {
            bindingList = new List<BindingSerializable>();
            bindingList.AddRange(keyboardBindingList);
            return true;
        }
    }
    public void SetKeyboardBindingList(InputActionMap inputMap)
    {
        if (keyboardBindingList == null)
        {
            keyboardBindingList = new List<BindingSerializable>();
        }
        keyboardBindingList.Clear();

        foreach (var binding in inputMap.bindings)
        {
            if (!string.IsNullOrEmpty(binding.overridePath))
            {
                keyboardBindingList.Add(new BindingSerializable(binding.id.ToString(), binding.overridePath));
            }
        }
    }
    public bool GetGamepadBindingList(out List<BindingSerializable> bindingList)
    {
        if (gamepadBindingList == null)
        {
            bindingList = null;
            return false;
        }
        else
        {
            bindingList = new List<BindingSerializable>();
            bindingList.AddRange(gamepadBindingList);
            return true;
        }
    }
    public void SetGamepadBindingList(InputActionMap inputMap)
    {
        if (gamepadBindingList == null)
        {
            gamepadBindingList = new List<BindingSerializable>();
        }
        gamepadBindingList.Clear();

        foreach (var binding in inputMap.bindings)
        {
            if (!string.IsNullOrEmpty(binding.overridePath))
            {
                customBindingsGamepad = true;
                gamepadBindingList.Add(new BindingSerializable(binding.id.ToString(), binding.overridePath));
            }
        }
    }
    public bool GetPlayerTwoBindingList(out List<BindingSerializable> bindingList)
    {
        if (playerTwoBindingList == null)
        {
            bindingList = null;
            return false;
        }
        else
        {
            bindingList = new List<BindingSerializable>();
            bindingList.AddRange(playerTwoBindingList);
            return true;
        }
    }
    public void SetPlayerTwoBindingList(InputActionMap inputMap)
    {
        if (playerTwoBindingList == null)
        {
            playerTwoBindingList = new List<BindingSerializable>();
        }
        playerTwoBindingList.Clear();

        foreach (var binding in inputMap.bindings)
        {
            if (!string.IsNullOrEmpty(binding.overridePath))
            {
                playerTwoBindingList.Add(new BindingSerializable(binding.id.ToString(), binding.overridePath));
            }
        }
    }
    public bool GetCustomBindingsGamepad()
    {
        return customBindingsGamepad;
    }

    public bool GetGameTimer()
    {
        return gameTimer;
    }
    public void SetGameTimer(bool value)
    {
        gameTimer = value;
    }
    public bool GetSkipCutscenes()
    {
        return skipCutscenes;
    }
    public void SetSkipCutscenes(bool value)
    {
        skipCutscenes = value;
    }
    public bool GetCountdownTimer()
    {
        return countdownTimer;
    }
    public void SetCountdownTimer(bool value)
    {
        countdownTimer = value;
    }
    public float GetMasterVolume()
    {
        return masterVolume;
    }
    public void SetMasterVolume(float value)
    {
        masterVolume = value;
    }
    public float GetMusicVolume()
    {
        return musicVolume;
    }
    public void SetMusicVolume(float value)
    {
        musicVolume = value;
    }
    public float GetEffectsVolume()
    {
        return effectsVolume;
    }
    public void SetEffectsVolume(float value)
    {
        effectsVolume = value;
    }
    public byte GetUIAlphaMask()
    {
        return uiAlphaMask;
    }
    public void SetUIAlphaMask(byte value)
    {
        uiAlphaMask = value;
    }
    public byte GetGameplayAlphaMask()
    {
        return gameplayAlphaMask;
    }
    public void SetGameplayAlphaMask(byte value)
    {
        gameplayAlphaMask = value;
    }
    public int GetWindowWidth()
    {
        return windowWidth;
    }
    public void SetWindowWidth(int width)
    {
        windowWidth = width;
    }
    public int GetWindowHeight()
    {
        return windowHeight;
    }
    public void SetWindowHeight(int height)
    {
        windowHeight = height;
    }
    public bool GetVSync()
    {
        if (vSync > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public void SetVSync(bool value)
    {
        if (value)
        {
            vSync = 1;
        }
        else
        {
            vSync = 0;
        }
    }
    public void RunVSync()
    {
        QualitySettings.vSyncCount = vSync;
    }
    public int GetTargetFPS()
    {
        return targetFPS;
    }
    public void SetTargetFPS(int fps)
    {
        targetFPS = fps;
    }
    public void RunTargetFPS()
    {
        Application.targetFrameRate = targetFPS;
    }
    public FullScreenMode GetScreenMode()
    {
        return screenMode;
    }
    public void SetScreenMode(FullScreenMode screenMode)
    {
        if (this.screenMode == FullScreenMode.Windowed)
        {
            SaveWindowSize();
        }
        this.screenMode = screenMode;
    }

    public void RunScreenMode()
    {
        switch (screenMode)
        {
            case FullScreenMode.Windowed:
                Screen.SetResolution(windowWidth, windowHeight, FullScreenMode.Windowed);
                break;
            case FullScreenMode.FullScreenWindow:
                Screen.SetResolution(targetResolution.width, targetResolution.height, FullScreenMode.FullScreenWindow);
                break;
            case FullScreenMode.ExclusiveFullScreen:
                Screen.SetResolution(targetResolution.width, targetResolution.height, FullScreenMode.ExclusiveFullScreen);
                break;
        }
    }
    private void SaveWindowSize()
    {
        SetWindowWidth(Screen.width);
        SetWindowHeight(Screen.height);
    }
    public bool GetUtilityOverlayOn()
    {
        return utilityOverlayOn;
    }
    public void SetUtilityOverlayOn(bool value)
    {
        utilityOverlayOn = value;
    }
    public (int width, int height) GetMaxNativeResolution()
    {
        Resolution[] resolutions = Screen.resolutions; //Screen.resolutions sorts in accending order
        Resolution resolution = resolutions[resolutions.Length - 1]; // Get max resolution in list
        return (resolution.width, resolution.height);
    }
    public (int width, int height) GetSecondNativeResolution()
    {
        Resolution[] resolutions = Screen.resolutions; //Screen.resolutions sorts in accending order
        Resolution resolution = resolutions[resolutions.Length - 2]; // Get second largest resolution in list
        return (resolution.width, resolution.height);
    }
    public List<(int width, int height)> GetNativeResolutionList()
    {
        Resolution[] resolutions = Screen.resolutions;
        List<(int width, int height)> resolutionsList = new List<(int width, int height)>();

        foreach (Resolution resolution in resolutions)
        {
            resolutionsList.Add((resolution.width, resolution.height));
        }

        return resolutionsList;
    }
    public (int width, int height) GetTargetResolution()
    {
        return targetResolution;
    }
    public void SetTargetResolution((int width, int height) resolution)
    {
        targetResolution = resolution;
    }
    public void SetTargetResolution(int width, int height)
    {
        targetResolution = (width, height);
    }
}
