using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputs : MonoBehaviour
{
    public enum InputMapValue
    {
        KEYBOARD,
        GAMEPAD,
        PLAYER_TWO
    }
    public enum InputActionValue
    {
        NONE = 0,
        SWITCH_WEAPON = 11,
        BURST = 12,
        PAUSE = 13, // Value == Number of true inputs in total (NUM_INPUTS)
        RIGHT_PRESS = 1,
        LEFT_PRESS = 2,
        CROUCH_PRESS = 3,
        UP_PRESS = 4,
        GUARD_PRESS = 5,
        JUMP_PRESS = 6,
        DASH_PRESS = 7,
        LIGHT_PRESS = 8,
        MEDIUM_PRESS = 9,
        HEAVY_PRESS = 10,
        RIGHT_RELEASE = -1,
        LEFT_RELEASE = -2,
        CROUCH_RELEASE = -3,
        UP_RELEASE = -4,
        GUARD_RELEASE = -5,
        JUMP_RELEASE = -6,
        DASH_RELEASE = -7,
        LIGHT_RELEASE = -8,
        MEDIUM_RELEASE = -9,
        HEAVY_RELEASE = -10
    }
    public enum ComboInputValue
    {
        RIGHT_PRESS = InputActionValue.RIGHT_PRESS,
        LEFT_PRESS = InputActionValue.LEFT_PRESS,
        CROUCH_PRESS = InputActionValue.CROUCH_PRESS,
        UP_PRESS = InputActionValue.UP_PRESS,
        GUARD_PRESS = InputActionValue.GUARD_PRESS,
        JUMP_PRESS = InputActionValue.JUMP_PRESS,
        DASH_PRESS = InputActionValue.DASH_PRESS,
        LIGHT_PRESS = InputActionValue.LIGHT_PRESS,
        MEDIUM_PRESS = InputActionValue.MEDIUM_PRESS,
        HEAVY_PRESS = InputActionValue.HEAVY_PRESS,
        RIGHT_RELEASE = InputActionValue.RIGHT_RELEASE,
        LEFT_RELEASE = InputActionValue.LEFT_RELEASE,
        CROUCH_RELEASE = InputActionValue.CROUCH_RELEASE,
        UP_RELEASE = InputActionValue.UP_RELEASE,
        GUARD_RELEASE = InputActionValue.GUARD_RELEASE,
        JUMP_RELEASE = InputActionValue.JUMP_RELEASE,
        DASH_RELEASE = InputActionValue.DASH_RELEASE,
        LIGHT_RELEASE = InputActionValue.LIGHT_RELEASE,
        MEDIUM_RELEASE = InputActionValue.MEDIUM_RELEASE,
        HEAVY_RELEASE = -InputActionValue.HEAVY_RELEASE
    }

    public const int NUM_INPUTS = (int)InputActionValue.PAUSE;

    [SerializeField] private UserData userData = null;


    // Return 1 if input is an attack press, -1 if input is an attack release, and 0 if neither.
    public static int InputIsAttack(InputActionValue input)
    {
        switch (input)
        {
            case InputActionValue.LIGHT_PRESS:
                return 1;
            case InputActionValue.MEDIUM_PRESS:
                return 1;
            case InputActionValue.HEAVY_PRESS:
                return 1;
            case InputActionValue.LIGHT_RELEASE:
                return -1;
            case InputActionValue.MEDIUM_RELEASE:
                return -1;
            case InputActionValue.HEAVY_RELEASE:
                return -1;
            default:
                return 0;
        }
    }
    public static bool InputIsComboValid(InputActionValue input)
    {
        if(Enum.IsDefined(typeof(ComboInputValue), (int)input))
        {
            return true;
        }
        return false;
    }

    public void LoadKeyBinds(InputActionAsset inputAsset)
    {
        InputActionMap keyboardMap = inputAsset.FindActionMap("Keyboard");
        InputActionMap gamepadMap = inputAsset.FindActionMap("Gamepad");
        InputActionMap playerTwoMap = inputAsset.FindActionMap("PlayerTwo");

        LoadKeyboardBinds(keyboardMap);
        LoadGamepadBinds(gamepadMap);
        LoadPlayerTwoBinds(playerTwoMap);
    }
    private void LoadKeyboardBinds(InputActionMap inputMap)
    {
        List<UserData.BindingSerializable> keyboardBindingList;
        if (userData.GetKeyboardBindingList(out keyboardBindingList))
        {
            Dictionary<System.Guid, string> overrides = new Dictionary<System.Guid, string>();
            foreach(var item in keyboardBindingList)
            {
                overrides.Add(new System.Guid(item.id), item.path);
            }

            var bindings = inputMap.bindings;
            for (int i = 0; i < bindings.Count; ++i)
            {
                if (overrides.TryGetValue(bindings[i].id, out string overridePath))
                {
                    inputMap.ApplyBindingOverride(i, new InputBinding { overridePath = overridePath });
                }
            }
        }
    }
    private void LoadGamepadBinds(InputActionMap inputMap)
    {
        List<UserData.BindingSerializable> gamepadBindingList;
        if (userData.GetKeyboardBindingList(out gamepadBindingList))
        {
            Dictionary<System.Guid, string> overrides = new Dictionary<System.Guid, string>();
            foreach (var item in gamepadBindingList)
            {
                overrides.Add(new System.Guid(item.id), item.path);
            }

            var bindings = inputMap.bindings;
            for (int i = 0; i < bindings.Count; ++i)
            {
                if (overrides.TryGetValue(bindings[i].id, out string overridePath))
                {
                    inputMap.ApplyBindingOverride(i, new InputBinding { overridePath = overridePath });
                }
            }
        }
    }
    private void LoadPlayerTwoBinds(InputActionMap inputMap)
    {
        List<UserData.BindingSerializable> playerTwoBindingList;
        if (userData.GetKeyboardBindingList(out playerTwoBindingList))
        {
            Dictionary<System.Guid, string> overrides = new Dictionary<System.Guid, string>();
            foreach (var item in playerTwoBindingList)
            {
                overrides.Add(new System.Guid(item.id), item.path);
            }

            var bindings = inputMap.bindings;
            for (int i = 0; i < bindings.Count; ++i)
            {
                if (overrides.TryGetValue(bindings[i].id, out string overridePath))
                {
                    inputMap.ApplyBindingOverride(i, new InputBinding { overridePath = overridePath });
                }
            }
        }
    }
}
