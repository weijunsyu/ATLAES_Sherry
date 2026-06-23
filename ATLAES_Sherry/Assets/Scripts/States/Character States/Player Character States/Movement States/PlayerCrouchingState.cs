using UnityEngine;

public class PlayerCrouchingState : IState
{

    private PlayerStateController playerController = null;
    private StateMachine stateMachine = null;
    private MovementController movementController = null;
    private AnimationController animationController = null;

    private PlayerAnimations animations = null;
    private Coroutine animate = null;

    private double timeInSeconds = 0d;

    public PlayerCrouchingState(PlayerStateController playerController, StateMachine stateMachine)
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

        animationController.SetSprite(animations.crouch[0]);
        
        AdvancedMovement.Crouch(movementController);
        movementController.SetPhysicsMaterialSlope(movementController.IsOnSlope());
        BasicMovement.StopHorizontal(movementController, true);
        
    }
    public void ExecuteLogic()
    {
        timeInSeconds += Time.deltaTime;
        if(timeInSeconds >= GameConstants.STATE_CHARGE_UP_TIME)
        {
            playerController.crouchingChargeTimer = 0;
            playerController.isChargedCrouching = true;
        }
    }
    public void ExecutePhysics()
    {
        if (movementController.IsAirborne())
        {
            if (AdvancedMovement.CanStand(movementController))
            {
                stateMachine.ChangeState(playerController.fallingState); // Go to falling state
                return;
            }
        }
        if (!playerController.playerInputData.pressedInputs[3]) // crouch release
        {
            if (AdvancedMovement.CanStand(movementController))
            {
                stateMachine.ChangeState(playerController.standingState);
                return;
            }
        }

        HandleInput(playerController.playerInputData);
        HandleInputOnce(playerController.playerInputData);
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
    public void HandleInput(PlayerInputData inputData)
    {
        if (inputData.pressedInputs[1]) // Turn right
        {
            BasicMovement.FaceRight(movementController);
        }
        else if (inputData.pressedInputs[2]) // Turn left
        {
            BasicMovement.FaceLeft(movementController);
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
        else if (inputData.inputTokens[5]) // Guard
        {
            inputData.EatInputToken(5);
            stateMachine.ChangeState(playerController.crouchingGuardState);
        }
        else if (inputData.inputTokens[7]) // Dash
        {
            inputData.EatInputToken(7);
            if (!movementController.IsAirborne())
            {
                stateMachine.ChangeState(playerController.dashingState);
            }
        }
        else if (inputData.inputTokens[6]) // Jump
        {
            inputData.EatInputToken(6);
        }
    }
}
