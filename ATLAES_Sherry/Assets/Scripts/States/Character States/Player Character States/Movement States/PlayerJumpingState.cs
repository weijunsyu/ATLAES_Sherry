using UnityEngine;

public class PlayerJumpingState : IState
{
    private const float PLAYER_JUMP_VELOCITY = 9.5f;
    private const float PLAYER_AIR_MOVE_SPEED = 5.0f;

    private PlayerStateController playerController = null;
    private StateMachine stateMachine = null;
    private MovementController movementController = null;
    private AnimationController animationController = null;

    private PlayerAnimations animations = null;

    public PlayerJumpingState(PlayerStateController playerController, StateMachine stateMachine)
    {
        this.playerController = playerController;
        this.stateMachine = stateMachine;

        movementController = playerController.movementController;
        animationController = playerController.animationController;
        animations = (PlayerAnimations)animationController.animationsList;

    }

    public void Enter()
    {
        animationController.SetSprite(animations.jump[0]);

        movementController.SetCollider(movementController.jumpApexColliderSize, movementController.jumpApexColliderOffset);
        BasicMovement.Jump(movementController, PLAYER_JUMP_VELOCITY);
    }
    public void ExecuteLogic()
    {
        if (movementController.GetVelocity().y <= 4.5f) // If half speed of init jump
        {
            animationController.SetSprite(animations.jump[1]);
        }
    }
    public void ExecutePhysics()
    {
        if (movementController.GetVelocity().y <= 0) // If falling
        {
            stateMachine.ChangeState(playerController.fallingState);
            return;
        }
        if (playerController.HandleSlideCheck())
        {
            stateMachine.ChangeState(playerController.slidingState);
            return;
        }

        playerController.HandleAirborneMoveInput(PLAYER_AIR_MOVE_SPEED);
        HandleInputOnce(playerController.playerInputData);

        //handle falling, getting hit, and dying
    }
    public void Exit()
    {
        movementController.SetCollider(movementController.standColliderSize, movementController.standColliderOffset);
        playerController.playerInputData.ResetInputTokens();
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
        else if (inputData.inputTokens[7]) // Dash
        {
            inputData.EatInputToken(7);
            if (playerController.canAirDash)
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
