using UnityEngine;
using System;

public class PlayerInputData : MonoBehaviour
{
    public enum UserReadableInputValue
    {
        NONE,
        SWITCH_WEAPON,
        BURST,
        RIGHT,
        LEFT,
        DOWN,
        RIGHT_DOWN,
        LEFT_DOWN,
        UP,
        RIGHT_UP,
        LEFT_UP,
        GUARD,
        JUMP,
        DASH,
        LIGHT,
        MEDIUM,
        HEAVY
    }

    // Config parameters:
    private const int COMBO_BUFFER_CAPACITY = 20;

    // Cached References:

    // State Parameters and Objects:
    [HideInInspector] public FixedStack<(PlayerInputs.InputActionValue input, Double time)> comboBuffer = new FixedStack<(PlayerInputs.InputActionValue input, Double time)>(COMBO_BUFFER_CAPACITY);
    [HideInInspector] public bool[] pressedInputs = new bool[PlayerInputs.NUM_INPUTS + 1]; // where false is unpressed and index -> input
    [HideInInspector] public bool[] inputTokens = new bool[PlayerInputs.NUM_INPUTS + 1]; // Similar to pressedInputs except inputs are eaten on use

    private double timeCounter = 0d;
    private bool isLocked = false;


    // Unity Events:
    private void Start()
    {
        timeCounter = 0d;
        isLocked = false;
    }
    private void Update()
    {
        timeCounter += Time.deltaTime;
    }

    // Class Functions:
    public bool IsLocked()
    {
        return isLocked;
    }
    public void Lock()
    {
        isLocked = true;
    }
    public void Unlock()
    {
        isLocked = false;
    }
    public void ResetInputTokens()
    {
        for(int i = 0; i < PlayerInputs.NUM_INPUTS; i++)
        {
            inputTokens[i] = false;
        }
    }
    public void EatInputToken(int index)
    {
        inputTokens[index] = false;
    }
    public double GetBufferRelativeTime()
    {
        return timeCounter;
    }
    public void ResetComboBuffer()
    {
        timeCounter = 0d;
        comboBuffer.Reset();
    }
    public void AddToComboBuffer(PlayerInputs.InputActionValue rawInput)
    {
        double currentTime = timeCounter;
        if (PlayerInputs.InputIsComboValid(rawInput))
        {
            comboBuffer.Push((rawInput, currentTime));
            
            /*
            if (PlayerInputs.InputIsAttack(rawInput) == 0) // If input is NOT an attack
            {
                comboBuffer.Push((rawInput, currentTime));
            }
            */
        }
    }
    public void AddToInputArray(PlayerInputs.InputActionValue rawInput)
    {
        int value = (int)rawInput;

        if (rawInput == PlayerInputs.InputActionValue.PAUSE) // Input is PAUSE
        {
            for (int i = 0; i < pressedInputs.Length; i++)
            {
                pressedInputs[i] = false; // reset the array to all unpressed
            }
            pressedInputs[value] = true;
        }
        else if (value < 0) // Input is a RELEASE
        {
            pressedInputs[Math.Abs(value)] = false;
        }
        else // input is a PRESS
        {
            pressedInputs[value] = true;
        }
    }
    public void AddToTokenArray(PlayerInputs.InputActionValue rawInput)
    {
        int value = (int)rawInput;

        if (rawInput == PlayerInputs.InputActionValue.PAUSE) // Input is PAUSE
        {
            for (int i = 0; i < inputTokens.Length; i++)
            {
                inputTokens[i] = false; // reset the array to all unpressed
            }
            inputTokens[value] = true;
        }
        else if (value < 0) // Input is a RELEASE
        {
            inputTokens[Math.Abs(value)] = false;
        }
        else // input is a PRESS
        {
            inputTokens[value] = true;
        }
    }

    internal void PrintComboBuffer()
    {
        comboBuffer.Print(Debug.Log);
    }
}
