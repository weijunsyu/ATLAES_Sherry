using UnityEngine;

public class PlayerStandingGuardState : IState
{
    private static readonly float[] IDLE_TIMES = { 0.8f, 0.8f };

    private PlayerStateController playerController = null;
    private StateMachine stateMachine = null;
    private MovementController movementController = null;
    private AnimationController animationController = null;

    private PlayerAnimations animations = null;
    private Coroutine animate = null;

    private double timeInSeconds = 0d;
    private bool isArmed = false;

    public PlayerStandingGuardState(PlayerStateController playerController, StateMachine stateMachine)
    {
        this.playerController = playerController;
        this.stateMachine = stateMachine;

        movementController = playerController.movementController;
        animationController = playerController.animationController;
        animations = (PlayerAnimations)animationController.animationsList;
        animate = animationController.animate;
    }

    public void Enter()
    {
        timeInSeconds = 0;
        isArmed = false;
        if (playerController.playerCharacterData.GetPrimaryWeapon() != WeaponType.NONE)
        {
            isArmed = true;
        }
        
        RunAnimation();

        AdvancedMovement.Stand(movementController);
        movementController.SetPhysicsMaterialSlope(movementController.IsOnSlope());
        if (stateMachine.PeekPreviousState() == playerController.fallingState)
        {
            BasicMovement.StopHorizontal(movementController);
        }
        else
        {
            BasicMovement.StopHorizontal(movementController, true);
        }
    }
    public void ExecuteLogic()
    {
        timeInSeconds += Time.deltaTime;
        if (timeInSeconds >= GameConstants.STATE_CHARGE_UP_TIME)
        {
            playerController.standingGuardChargeTimer = 0d;
            playerController.isChargedStandingGuard = true;
        }
    }
    public void ExecutePhysics()
    {
        BasicMovement.StopHorizontal(movementController);

        if (movementController.IsAirborne())
        {
            stateMachine.ChangeState(playerController.fallingState); // Go to falling state
            return;
        }
        
        HandleInput(isArmed, playerController.playerInputData);
        HandleInputOnce(playerController.playerInputData);
        //getting hit, and dying
    }
    public void Exit()
    {
        if (animate != null)
        {
            animationController.StopAnimation(ref animate);
        }
        movementController.SetPhysicsMaterialSlope(false);
        playerController.playerInputData.ResetInputTokens();
    }
    private void HandleInput(bool isArmed, PlayerInputData inputData)
    {
        if (!inputData.pressedInputs[5]) // let go of guard
        {
            stateMachine.ChangeState(playerController.standingState);
        }

        if (isArmed)
        {
            if (playerController.playerInputData.pressedInputs[1]) // right
            {
                BasicMovement.FaceRight(movementController);
            }
            else if (playerController.playerInputData.pressedInputs[2]) // left
            {
                BasicMovement.FaceLeft(movementController);
            }
        }
        else // Not armed
        {
            if (playerController.playerInputData.pressedInputs[1] || 
                playerController.playerInputData.pressedInputs[2]) // right
            {
                stateMachine.ChangeState(playerController.walkingState);
                return;
            }
        }
    }
    private void HandleInputOnce(PlayerInputData inputData)
    {
        if (inputData.inputTokens[8]) // Light
        {
            inputData.EatInputToken(8);
            if (playerController.playerCharacterData.GetPrimaryWeapon() != WeaponType.NONE)
            {
                stateMachine.ChangeState(playerController.initActionState);
            }
        }
        else if (inputData.inputTokens[9]) // Medium
        {
            inputData.EatInputToken(9);
            if (playerController.playerCharacterData.GetPrimaryWeapon() != WeaponType.NONE)
            {
                stateMachine.ChangeState(playerController.initActionState);
            }
        }
        else if (inputData.inputTokens[10]) // Heavy
        {
            inputData.EatInputToken(10);
            if (playerController.playerCharacterData.GetPrimaryWeapon() != WeaponType.NONE)
            {
                stateMachine.ChangeState(playerController.initActionState);
            }
        }
        else if (inputData.inputTokens[3]) // Crouch
        {
            inputData.EatInputToken(3);
            stateMachine.ChangeState(playerController.crouchingGuardState);
        }
    }
    private void RunAnimation()
    {
        WeaponType weapon = playerController.playerCharacterData.GetPrimaryWeapon();
        switch (weapon)
        {
            case WeaponType.NONE:
                animationController.RunAnimation(animations.idle, IDLE_TIMES, ref animate, true);
                break;
            case WeaponType.UNARMED:
                animationController.RunAnimation(animations.uStandGuard, PlayerTimings.U_GUARD_TIMES, ref animate, true);
                break;
            case WeaponType.MAGIC:

                break;
            case WeaponType.GUN:

                break;
            case WeaponType.KATANA:

                break;
            case WeaponType.SWORD:

                break;
            case WeaponType.GREATSWORD:

                break;
            case WeaponType.DAGGER:

                break;
            case WeaponType.SPEAR:

                break;
            case WeaponType.NAGINATA:

                break;
            case WeaponType.CUBE:

                break;
            default:
                animationController.RunAnimation(animations.idle, IDLE_TIMES, ref animate, true);
                break;
        }
    }
}
