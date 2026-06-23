using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FeintRollState : IState
{
    public static readonly int[] U_FEINT_ROLL_INPUT = { 8, -1, -4, 1, -2, 4, 2 };
    public const int U_FEINT_ROLL_NUM_INPUTS = 7;
    public static readonly float[] U_FEINT_ROLL_TIMES = { 1f, 1f, 1f, 1f, 1f };
    public static readonly float[] U_FEINT_ROLL_FRAMES = { 1f, 3f, 1f };
    public const double U_FEINT_ROLL_DURATION = 5f;
    public const float U_FEINT_ROLL_HIT_STUN = 0f;
    public const float U_FEINT_ROLL_BLOCK_STUN = 0f;
    public static readonly Vector2 U_FEINT_ROLL_USE_FORCE = new Vector2(1f, 1f);
    public static readonly Vector2 U_FEINT_ROLL_BLOCK_FORCE = new Vector2(1f, 1f);
    public static readonly Vector2 U_FEINT_ROLL_HIT_FORCE = new Vector2(1f, 1f);


    private PlayerStateController playerController = null;
    private StateMachine stateMachine = null;
    private MovementController movementController = null;
    private PlayerActionController actionController = null;
    private AnimationController animationController = null;

    private PlayerAnimations animations = null;
    private Coroutine animate = null;

    public FeintRollState(PlayerStateController playerController, StateMachine stateMachine)
    {
        this.playerController = playerController;
        this.stateMachine = stateMachine;

        movementController = playerController.movementController;
        actionController = playerController.actionController;
        animationController = playerController.animationController;
        animations = (PlayerAnimations)animationController.animationsList;
        animate = animationController.animate;

        InitComboTree();
    }

    public void Enter()
    {

    }
    public void ExecuteLogic()
    {

    }
    public void ExecutePhysics()
    {

    }
    public void Exit()
    {

    }

    private void InitComboTree()
    {
        List<PlayerInputs.InputActionValue> comboList = new List<PlayerInputs.InputActionValue>();
        
        for(int i = 0; i < U_FEINT_ROLL_INPUT.Length; i++)
        {
            PlayerInputs.InputActionValue input = (PlayerInputs.InputActionValue)U_FEINT_ROLL_INPUT[i];
            comboList.Add(input);
        }
        
        playerController.playerUnarmedCombos.AddCombo(this, comboList);
    }
}
