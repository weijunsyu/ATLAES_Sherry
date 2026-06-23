using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SettingsData
{
    // User Data:
    public FullScreenMode screenMode;
    public (int width, int height) targetResolution;
    public int windowWidth;
    public int windowHeight;
    public bool utilityOverlayOn;
    public bool vSync;
    public int targetFPS;
    public byte uiAlphaMask;
    public byte gameplayAlphaMask;
    public int menuProgression;
    public float masterVolume;
    public float musicVolume;
    public float effectsVolume;
    public bool gameTimer;
    public bool skipCutscenes;
    public bool countdownTimer;
    public bool customBindingsGamepad;
    public bool checkpoints;
    public bool easyMode;
    public bool dynamicLights;
    public List<UserData.BindingSerializable> keyboardBindingList;
    public List<UserData.BindingSerializable> gamepadBindingList;
    public List<UserData.BindingSerializable> playerTwoBindingList;


    //constructor
    public SettingsData(UserData userData)
    {
        this.screenMode = userData.GetScreenMode();
        this.targetResolution = userData.GetTargetResolution();
        this.windowWidth = userData.GetWindowWidth();
        this.windowHeight = userData.GetWindowHeight();
        this.utilityOverlayOn = userData.GetUtilityOverlayOn();
        this.vSync = userData.GetVSync();
        this.targetFPS = userData.GetTargetFPS();
        this.uiAlphaMask = userData.GetUIAlphaMask();
        this.gameplayAlphaMask = userData.GetGameplayAlphaMask();
        this.masterVolume = userData.GetMasterVolume();
        this.musicVolume = userData.GetMusicVolume();
        this.effectsVolume = userData.GetEffectsVolume();
        this.gameTimer = userData.GetGameTimer();
        this.skipCutscenes = userData.GetSkipCutscenes();
        this.countdownTimer = userData.GetCountdownTimer();
        this.customBindingsGamepad = userData.GetCustomBindingsGamepad();
        this.checkpoints = userData.GetCheckpoints();
        this.easyMode = userData.GetEasyMode();
        this.dynamicLights = userData.GetDynamicLights();
        userData.GetKeyboardBindingList(out this.keyboardBindingList);
        userData.GetGamepadBindingList(out this.gamepadBindingList);
        userData.GetPlayerTwoBindingList(out this.playerTwoBindingList);
    }
}
