using UnityEngine;

public class PlayerCrouchingGuardState : IState
{
    private PlayerStateController playerController = null;
    private StateMachine stateMachine = null;
    private MovementController movementController = null;
    private AnimationController animationController = null;

    private PlayerAnimations animations = null;
    private Coroutine animate = null;

    private double timeInSeconds = 0d;

    public PlayerCrouchingGuardState(PlayerStateController playerController, StateMachine stateMachine)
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
        RunAnimation();
        movementController.SetPhysicsMaterialSlope(movementController.IsOnSlope());
        BasicMovement.StopHorizontal(movementController, true);
        AdvancedMovement.Crouch(movementController);
        timeInSeconds = 0d;
    }
    public void ExecuteLogic()
    {
        timeInSeconds += Time.deltaTime;
        if (timeInSeconds >= GameConstants.STATE_CHARGE_UP_TIME)
        {
            playerController.crouchingGuardChargeTimer = 0d;
            playerController.isChargedCrouchingGuard = true;
        }
    }
    public void ExecutePhysics()
    {
        if (movementController.IsAirborne()) // if airborne
        {
            stateMachine.ChangeState(playerController.fallingState); // Go to falling state
            return;
        }
        if (!playerController.playerInputData.pressedInputs[5]) // guard release
        {
            stateMachine.ChangeState(playerController.crouchingState);
            return;
        }
        if (!playerController.playerInputData.pressedInputs[3]) // crouch release
        {
            if (AdvancedMovement.CanStand(movementController))
            {
                stateMachine.ChangeState(playerController.standingGuardState);
                return;
            }
        }
        HandleMoveInput(playerController.playerInputData);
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
    private void HandleMoveInput(PlayerInputData inputData)
    {
        if (inputData.pressedInputs[1]) // right
        {
            BasicMovement.FaceRight(movementController);
        }
        else if (inputData.pressedInputs[2]) // left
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
    }
    private void RunAnimation()
    {
        WeaponType primaryWeapon = playerController.playerCharacterData.GetPrimaryWeapon();

        switch (primaryWeapon)
        {
            case WeaponType.NONE:
                animationController.SetSprite(animations.crouch[0]);
                break;
            case WeaponType.UNARMED:
                animationController.SetSprite(animations.uCrouchGuard[0]);
                break;
            default:
                animationController.SetSprite(animations.crouch[0]);
                break;
        }
    }
}
