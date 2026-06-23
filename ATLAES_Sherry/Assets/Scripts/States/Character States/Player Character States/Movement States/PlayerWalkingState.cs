using UnityEngine;

public class PlayerWalkingState : IState
{
    private const float PLAYER_WALK_SPEED = 2.2f;
    private static readonly float[] WALK_TIMES = { 0.125f, 0.125f, 0.125f, 0.125f, 0.125f, 0.125f, 0.125f, 0.125f };

    private PlayerStateController playerController = null;
    private StateMachine stateMachine = null;
    private MovementController movementController = null;
    private AnimationController animationController = null;

    private PlayerAnimations animations = null;
    private Coroutine animate = null;


    public PlayerWalkingState(PlayerStateController playerController, StateMachine stateMachine)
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
        animationController.RunAnimation(animations.walkForwards, WALK_TIMES, ref animate, true);
    }
    public void ExecuteLogic()
    {

    }
    public void ExecutePhysics()
    {
        if (movementController.IsAirborne())
        {
            stateMachine.ChangeState(playerController.fallingState);
            return;
        }
        
        HandleMoveInput(PLAYER_WALK_SPEED);
        HandleInputOnce(playerController.playerInputData);
        //getting hit, and dying
    }
    public void Exit()
    {
        if (animate != null)
        {
            animationController.StopAnimation(ref animate);
        }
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
        else if (inputData.inputTokens[6]) // Jump
        {
            inputData.EatInputToken(6);
            stateMachine.ChangeState(playerController.jumpingState);
        }
        else if (inputData.inputTokens[3]) // Crouch
        {
            inputData.EatInputToken(3);
            stateMachine.ChangeState(playerController.crouchingState);
        }
        else if (inputData.inputTokens[7]) // Dash
        {
            inputData.EatInputToken(7);
            stateMachine.ChangeState(playerController.dashingState);
        }
    }
    private void HandleMoveInput(float speed)
    {
        if (!playerController.playerInputData.pressedInputs[5]) // Let go of guard
        {
            stateMachine.ChangeState(playerController.standingState);
        }
        else
        {
            if (playerController.playerInputData.pressedInputs[1] == true) // right
            {
                BasicMovement.Move(movementController, speed);
            }
            else if (playerController.playerInputData.pressedInputs[2] == true) // left
            {
                BasicMovement.Move(movementController, -speed);
            }
            else // right and left both unpressed (Guard still held)
            {
                stateMachine.ChangeState(playerController.standingGuardState);
            }
        }
    }
}
