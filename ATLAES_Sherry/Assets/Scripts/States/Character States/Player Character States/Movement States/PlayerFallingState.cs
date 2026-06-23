using UnityEngine;

public class PlayerFallingState : IState
{
    private static readonly float[] FALL_TIMES = { 0.1f, 0.1f };

    private PlayerStateController playerController = null;
    private StateMachine stateMachine = null;
    private MovementController movementController = null;
    private AnimationController animationController = null;

    private PlayerAnimations animations = null;
    private Coroutine animate = null;

    private double timeInSeconds = 0d;

    public PlayerFallingState(PlayerStateController playerController, StateMachine stateMachine)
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
        timeInSeconds = 0d;

        animationController.RunAnimation(animations.fall, FALL_TIMES, ref animate, true);

        AdvancedMovement.Stand(movementController);
    }
    public void ExecuteLogic()
    {
        timeInSeconds += Time.deltaTime;
    }
    public void ExecutePhysics()
    {
        if (movementController.IsAirborne() == false) // if grounded
        {
            stateMachine.ChangeState(playerController.standingState); // Go to standing state
            return;
        }

        if (playerController.HandleSlideCheck())
        {
            stateMachine.ChangeState(playerController.slidingState);
            return;
        }

        playerController.HandleAirborneMoveInput(PlayerTimings.PLAYER_AIR_MOVE_SPEED);
        HandleInputOnce(playerController.playerInputData);

        //handle falling, getting hit, and dying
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
            if (stateMachine.PeekPreviousState() == playerController.slidingState)
            {
                // coyote jump but with sliding
                if (timeInSeconds < GameConstants.SLIDE_JUMP_BUFFER)
                {
                    if (AdvancedMovement.CheckSlideFar(movementController))
                    {
                        stateMachine.ChangeState(playerController.slidingJumpState);
                    }
                    else
                    {
                        BasicMovement.TurnAround(movementController);
                        stateMachine.ChangeState(playerController.slidingJumpState);
                    }

                }
            }
            else if (stateMachine.PeekPreviousState() == playerController.movingState)
            {
                if (timeInSeconds < GameConstants.COYOTE_JUMP_DELAY)
                {
                    stateMachine.ChangeState(playerController.jumpingState);
                }
            }
            else // Previous state was NOT moving state or sliding state
            {
                playerController.jumpBufferTimer = 0d; // Reset the timer
                playerController.jumpInputBuffer = true; // Buffer the jump command
            }
        }
    }
}
