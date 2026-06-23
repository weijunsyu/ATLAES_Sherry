using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;

public enum GameMode
{
    NONE,
    SINGLEPLAYER,
    LOCAL_MULTIPLAYER,
    ONLINE_MULTIPLAYER
}


public class MasterManager : MonoBehaviour
{
    #region Config Parameters
    #endregion

    #region Cached References
    #region Cached Public References
    [SerializeField] public AudioMixer mixer = null;
    #endregion
    #region Cached Private References
    [SerializeField] private Canvas utilityOverlay = null;
    [SerializeField] private PlayerInputs playerInputs = null;
    [SerializeField] private InputActionAsset inputAsset = null;
    // Singleplayer Persistent Data
    [SerializeField] private UserData userData = null;
    [SerializeField] private WorldData worldData = null;
    #endregion
    #endregion



    // State Parameters and Objects:

    // General Game Parameters
    public static double timeInSeconds = 0d;
    public static double playTimeInSeconds = 0d;
    public static bool startTimingGameplay = false;
    public static double fps = 0d;
    public static GameMode gameMode = GameMode.NONE;
    public static double ping = 0d; // ping in ms


    // Unity Events:
    private void Awake()
    {
        KeepPersistentStatus();
        
        #region WINDOWS SPECIFIC: DO NOT REMOVE
        // Clamp the min window size on Windows platform.
        if (Application.platform == RuntimePlatform.WindowsPlayer)
        {
            MinimumWindowSize.Set(GameConstants.MIN_WINDOW_WIDTH, GameConstants.MIN_WINDOW_HEIGHT);
        }
        #endregion
    }
    private void Start()
    {
        LoadSettings();
        playerInputs.LoadKeyBinds(inputAsset);
        
        /* START DEBUGGING */

        /* END DEBUGGING */
    }

    public void Update()
    {
        fps = 1 / Time.unscaledDeltaTime;
        timeInSeconds += Time.unscaledDeltaTime;

        if (startTimingGameplay)
        {
            playTimeInSeconds += Time.unscaledDeltaTime;
        }

        if (gameMode == GameMode.SINGLEPLAYER)
        {
            if (userData.GetGameTimer())
            {
                HUDLogic.SetHudTimerText(playTimeInSeconds, false);
            }
        }

        /* START DEBUGGING */
        if (userData.GetGameTimer())
        {
            playTimeInSeconds += Time.unscaledDeltaTime;
            HUDLogic.SetHudTimerText(playTimeInSeconds, false);
        }
        else
        {
            playTimeInSeconds = 0;
            HUDLogic.SetHudTimerEmpty();
        }
        /* END DEBUGGING */
    }

    private void OnApplicationQuit()
    {
        FullScreenMode screenMode = userData.GetScreenMode();
        if (screenMode == FullScreenMode.Windowed)
        {
            userData.SetWindowWidth(Screen.width);
            userData.SetWindowHeight(Screen.height);
        }
        SaveSettings();

        #region WINDOWS SPECIFIC: DO NOT REMOVE
        if (Application.platform == RuntimePlatform.WindowsPlayer)
        {
            MinimumWindowSize.Reset();
        }
        #endregion
    }
    // Class Functions:

    public void ToggleUtilityOverlay(bool value)
    {
        utilityOverlay.enabled = value;
    }

    // Saving and Loading of User data
    // which remembers default users settings to be enabled during startup
    public void SaveSettings()
    {
        SaveSystem.SaveSettingsData(userData);
    }
    public bool LoadSettings()
    {
        SettingsData settings = SaveSystem.LoadSettingsData();

        if (settings != null)
        {
            //Load Data
            userData.LoadData(settings);
            
            //Check for invalid settings and correct them if any
            userData.CheckInvalidResolutionSettings();

            //Run the loaded settings immediate
            userData.RunAllUserData();
            ToggleUtilityOverlay(userData.GetUtilityOverlayOn());

            return true;
        }
        else
        {
            // Save settings file not found:
            // Reset all values, then create new save
            userData.ResetAllUserData(inputAsset);
            SaveSettings();
            LoadSettings();
            return false;
        }
    }

    // Saving and Loading Wrapper Fuctionality
    public void SaveGame(int saveNumber, PlayerCharacterData playerCharacterData)
    {
        SaveSystem.SavePlayerData(saveNumber, worldData, playerCharacterData);
    }
    // Return true if load successful, false otherwise
    public bool LoadGame(int saveNumber, PlayerCharacterData playerCharacterData)
    {
        SaveData data = SaveSystem.LoadPlayerData(saveNumber);

        if (data != null) //savefile exists
        {
            // World Data (Singleplayer Only)
            worldData.SetWorldType(data.worldType);
            worldData.SetGameEnding(data.gameEnding);
            worldData.SetBossesDefeated(data.bossesDefeated);
            worldData.SetFinishGameTime(data.finishGameTime);
            worldData.SetPlayTime(data.playTime);
            // Player Data (Singleplayer Only)
            playerCharacterData.SetCurrentHP(data.currentHP);
            playerCharacterData.SetPrimaryWeapon(data.primaryWeapon);
            playerCharacterData.SetSecondaryWeapon(data.secondaryWeapon);
            playerCharacterData.SetLocationSceneIndex(data.locationSceneIndex);

            return true;
        }
        else //savefile does not exist
        {
            return false;
        }
    }
    public void ResetUser()
    {
        // Reset Settings
        userData.ResetAllUserData(inputAsset);
        
        //Check for invalid settings and correct them if any
        userData.CheckInvalidResolutionSettings();

        //Run the loaded settings immediate
        userData.RunAllUserData();
        ToggleUtilityOverlay(userData.GetUtilityOverlayOn());
    }

    private void KeepPersistentStatus()
    {
        int gameStatusCount = FindObjectsOfType<MasterManager>().Length;
        if (gameStatusCount > 1)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }
}
