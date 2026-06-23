using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class HUDLogic : MonoBehaviour
{
    [SerializeField] private UserData userData;
    [SerializeField] private WorldData worldData;

    [Header("Player Character Data")]
    [SerializeField] private PlayerCharacterData playerOneCharacterData;
    [SerializeField] private PlayerCharacterData playerTwoCharacterData;
    [Header("Center Timer")]
    [SerializeField] private TextMeshProUGUI hudTimer;
    [Header("Player 1 Health Bar")]
    [SerializeField] private Slider playerOneHealthBarBlue;
    [SerializeField] private Slider playerOneHealthBarRed;
    [SerializeField] private TextMeshProUGUI playerOneHealthText;
    [Header("Other/Player 2 Health Bar")]
    [SerializeField] private Slider playerTwoHealthBarBlue;
    [SerializeField] private Slider playerTwoHealthBarRed;
    [SerializeField] private TextMeshProUGUI playerTwoHealthText;

    private static string hudTimerText = "ERROR";

    private void Awake()
    {
        playerOneHealthBarBlue.maxValue = GameConstants.MAX_HP;
        playerOneHealthBarRed.maxValue = GameConstants.MAX_HP;
        playerTwoHealthBarBlue.maxValue = GameConstants.MAX_HP;
        playerTwoHealthBarRed.maxValue = GameConstants.MAX_HP;

        playerOneHealthBarBlue.minValue = 0;
        playerOneHealthBarRed.minValue = 0;
        playerTwoHealthBarBlue.minValue = 0;
        playerTwoHealthBarRed.minValue = 0;

    }

    private void Update()
    {
        hudTimer.text = hudTimerText;

        playerOneHealthBarBlue.value = playerOneCharacterData.GetRecoveryHP();
        playerOneHealthBarRed.value = playerOneCharacterData.GetCurrentHP();
        playerOneHealthText.text = playerOneCharacterData.GetCurrentHP().ToString();
        
        playerTwoHealthBarBlue.value = playerTwoCharacterData.GetRecoveryHP();
        playerTwoHealthBarRed.value = playerTwoCharacterData.GetCurrentHP();
        playerTwoHealthText.text = playerTwoCharacterData.GetCurrentHP().ToString();
    }
    public static void SetHudTimerEmpty()
    {
        hudTimerText = "";
    }
    public static string GetHudTimerText()
    {
        return hudTimerText;
    }
    public static void SetHudTimerText(double time, bool countdown=true)
    {
        if (countdown)
        {
            hudTimerText = CorrectCountdownValue(time);
        }
        else
        {
            hudTimerText = CorrectCountupValue(time);
        }
    }

    private static string CorrectCountdownValue(double time)
    {
        string value = time.ToString("0");

        int numDigits = value.Length;
        if (numDigits > GameConstants.MAX_WHOLE_DIGITS_IN_TIMER)
        {
            string eValue = (double.Parse(value)).ToString("0.00e0");
            int numEDigits = eValue.Length;
            if (numEDigits > GameConstants.MAX_E_VALUE_LENGTH_IN_TIMER)
            {
                return "NaN";
            }
            //convert number to scientific notation.
            return eValue;
        }
        return value;
    }
    private static string CorrectCountupValue(double time)
    {
        TimeSpan timeSpan = TimeSpan.FromSeconds(time);
        string formattedTime;
        if (timeSpan.Days > 0)
        {
            int hours = (timeSpan.Days * 24) + timeSpan.Hours;
            formattedTime = string.Format("{0:D2}:{1:D2}",
                        hours,
                        timeSpan.Minutes);
        }
        else
        {
            formattedTime = string.Format("{0:D2}:{1:D2}:{2:D2}",
                        timeSpan.Hours,
                        timeSpan.Minutes,
                        timeSpan.Seconds);
        }
        return formattedTime;
    }
}
