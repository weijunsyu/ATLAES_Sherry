using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInputData))]
public class PlayerInputController : MonoBehaviour
{

    //Config Parameters:

    // Cached References:
    [SerializeField] private PlayerInputData playerInputData = null;
    private PlayerInput playerInput = null;

    // State Parameters and Objects:
    private int[] socdRightLeft = new int[4] { 1, 2, 0, 0 }; /* Simultaneous Opposing Cardinal Directions (To determine left or right precedence)
                                                                Where [0] = (int)Input of [2], [1] = (int)Input of [3],  [2] = Right, [3] = Left
                                                                Where the value: -1 = physically pressed but release in code, 0 = released, 1 = pressed */
    private int[] socdDownUp = new int[4] { 3, 4, 0, 0 };    // Input order: Crouch , Up

    // Event System:
    public delegate void PauseDelegate(object sender);
    public static event PauseDelegate OnPauseClickEvent;


    // Unity Events:
    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
    }
    private void OnEnable()
    {
        PauseMenuLogic.OnResumeEvent += HandleResume;
    }
    private void OnDisable()
    {
        PauseMenuLogic.OnResumeEvent -= HandleResume;
    }

    // Class Functions:
    private void HandleResume(object sender)
    {
        playerInput.enabled = true;
    }

    public void PauseInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            EvaluatePerformAction(PlayerInputs.InputActionValue.PAUSE);

            playerInput.enabled = false; // dissallow inputs
            if (OnPauseClickEvent != null)
            {
                OnPauseClickEvent(this); // send event signalling pause of game
            }
        }
    }
    public void SwitchWeaponInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            EvaluatePerformAction(PlayerInputs.InputActionValue.SWITCH_WEAPON);
        }
    }
    public void BurstInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            EvaluatePerformAction(PlayerInputs.InputActionValue.BURST);
        }
    }
    public void RightInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            EvaluatePerformAction(PlayerInputs.InputActionValue.RIGHT_PRESS, socdRightLeft);
        }
        if (context.canceled)
        {
            EvaluatePerformAction(PlayerInputs.InputActionValue.RIGHT_RELEASE, socdRightLeft);
        }
    }
    public void LeftInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            EvaluatePerformAction(PlayerInputs.InputActionValue.LEFT_PRESS, socdRightLeft);
        }
        if (context.canceled)
        {
            EvaluatePerformAction(PlayerInputs.InputActionValue.LEFT_RELEASE, socdRightLeft);
        }
    }
    public void CrouchInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            EvaluatePerformAction(PlayerInputs.InputActionValue.CROUCH_PRESS, socdDownUp);
        }
        if (context.canceled)
        {
            EvaluatePerformAction(PlayerInputs.InputActionValue.CROUCH_RELEASE, socdDownUp);
        }
    }
    public void UpInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            EvaluatePerformAction(PlayerInputs.InputActionValue.UP_PRESS, socdDownUp);
        }
        if (context.canceled)
        {
            EvaluatePerformAction(PlayerInputs.InputActionValue.UP_RELEASE, socdDownUp);
        }
    }
    public void GuardInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            EvaluatePerformAction(PlayerInputs.InputActionValue.GUARD_PRESS);
        }
        if (context.canceled)
        {
            EvaluatePerformAction(PlayerInputs.InputActionValue.GUARD_RELEASE);
        }
    }
    public void JumpInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            EvaluatePerformAction(PlayerInputs.InputActionValue.JUMP_PRESS);
        }
        if (context.canceled)
        {
            EvaluatePerformAction(PlayerInputs.InputActionValue.JUMP_RELEASE);
        }
    }
    public void DashInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            EvaluatePerformAction(PlayerInputs.InputActionValue.DASH_PRESS);
        }
        if (context.canceled)
        {
            EvaluatePerformAction(PlayerInputs.InputActionValue.DASH_RELEASE);
        }
    }
    public void LightInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            EvaluatePerformAction(PlayerInputs.InputActionValue.LIGHT_PRESS);
        }
        if (context.canceled)
        {
            EvaluatePerformAction(PlayerInputs.InputActionValue.LIGHT_RELEASE);
        }
    }
    public void MediumInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            EvaluatePerformAction(PlayerInputs.InputActionValue.MEDIUM_PRESS);
        }
        if (context.canceled)
        {
            EvaluatePerformAction(PlayerInputs.InputActionValue.MEDIUM_RELEASE);
        }
    }
    public void HeavyInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            EvaluatePerformAction(PlayerInputs.InputActionValue.HEAVY_PRESS);
        }
        if (context.canceled)
        {
            EvaluatePerformAction(PlayerInputs.InputActionValue.HEAVY_RELEASE);
        }
    }

    // Cleans the output such that if left and right are being held the most recent input is taken.
    // Treats multiple buttons as if you let go of the old button and pressed only the new button even if
    // physically both buttons are being held. It then treats letting go of one of 2 held buttons as if you
    // let go of the currently active button and pressed the inactive button.
    private void EvaluatePerformAction(PlayerInputs.InputActionValue rawInput, int[] socd = null)
    {
        if (socd == null)
        {
            DoInput(rawInput);
        }
        else
        {
            // NOTE: Comments written for the specific case of right and left cleaning
            int firstInput = socd[0]; // right
            int secondInput = socd[1]; // left

            if ((int)rawInput == firstInput) // If right is being pressed
            {
                socd[2] = 1; //set right to pressed
                if (socd[3] == 1) // If left is pressed
                {
                    DoInput((PlayerInputs.InputActionValue)(-secondInput)); // if left is being held then unpress left
                    socd[3] = -1; //change status to physically held but unpressed
                }
                DoInput(rawInput); // press right
            }
            else if ((int)rawInput == -firstInput) // If right is being unpressed
            {
                socd[2] = 0; //set right to unpressed
                if (socd[3] == -1) // if direction was right
                {
                    DoInput(rawInput); //release right
                    socd[3] = 1; // Set left to pressed
                    DoInput((PlayerInputs.InputActionValue)secondInput); // press left
                }
                else if (socd[3] == 0) // if left was not pressed at all
                {
                    DoInput(rawInput); // simply release right (stop moving)
                }
                //if (socd[3] == 1) { } // if direction was left, do nothing as it has already been released
            }
            else if ((int)rawInput == secondInput) // If left is being pressed
            {
                socd[3] = 1; // Set left to pressed
                if (socd[2] == 1) // If right is pressed
                {
                    DoInput((PlayerInputs.InputActionValue)(-firstInput)); // Unpress right
                    socd[2] = -1; // set right to held but unpressed
                }
                DoInput(rawInput); // press left
            }
            else if ((int)rawInput == -secondInput) // If left is being unpressed
            {
                socd[3] = 0; // Set left to unpressed
                if (socd[2] == -1) // If right is held but not pressed
                {
                    DoInput(rawInput); // Release left
                    socd[2] = 1; // Set right to pressed
                    DoInput((PlayerInputs.InputActionValue)firstInput); // Press right
                }
                else if (socd[2] == 0) //If right is unpressed
                {
                    DoInput(rawInput); // Unpress Left
                }
                //if (socd[2] == 1) { }
            }
        }
    }
    private void DoInput(PlayerInputs.InputActionValue input)
    {
        if (!playerInputData.IsLocked())
        {
            playerInputData.AddToComboBuffer(input);
            playerInputData.AddToInputArray(input);
            playerInputData.AddToTokenArray(input);
        }
    }
}
