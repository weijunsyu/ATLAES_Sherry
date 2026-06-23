using UnityEngine;

public class PlayerSprintRecoveryState : IState
{
    private const double PLAYER_DASH_RECOVERY = 0.15d;

    private PlayerStateController playerController = null;
    private StateMachine stateMachine = null;
    private MovementController movementController = null;
    private AnimationController animationController = null;

    private PlayerAnimations animations = null;
    private Coroutine animate = null;

    private double timeInSeconds = 0d;


    public PlayerSprintRecoveryState(PlayerStateController playerController, StateMachine stateMachine)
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

        animationController.SetSprite(animations.dash[5]);

        BasicMovement.StopAll(movementController);
    }
    public void ExecuteLogic()
    {
        timeInSeconds += Time.deltaTime;

        if (timeInSeconds >= PLAYER_DASH_RECOVERY)
        {
            HandleInputExit(playerController.playerInputData);
        }
    }
    public void ExecutePhysics()
    {
        BasicMovement.StopAll(movementController);
        
        if (movementController.IsAirborne())
        {
            stateMachine.ChangeState(playerController.fallingState);
            return;
        }
        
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
    private void HandleInputExit(PlayerInputData inputData)
    {
        if (movementController.IsFacingRight())
        {
            if (inputData.pressedInputs[2])
            {
                // If is facing right and holding left input
                BasicMovement.TurnAround(movementController);
                stateMachine.ChangeState(playerController.sprintingState);
                return;
            }
        }
        else
        {
            if (inputData.pressedInputs[1])
            {
                // If is facing left and holding right input
                BasicMovement.TurnAround(movementController);
                stateMachine.ChangeState(playerController.sprintingState);
                return;
            }
        }
        stateMachine.ChangeState(playerController.standingState);
    }
    private void HandleInputOnce(PlayerInputData inputData)
    {
        if (inputData.inputTokens[6]) // Jump
        {
            inputData.EatInputToken(6);
            if (AdvancedMovement.CanStand(movementController)) // If can stand
            {
                if (!movementController.IsAirborne())
                {
                    stateMachine.ChangeState(playerController.jumpingState);
                }
            }
        }
        else if (inputData.inputTokens[3]) // Crouch
        {
            inputData.EatInputToken(3);
            if (!movementController.IsAirborne())
            {
                stateMachine.ChangeState(playerController.crouchingState);
            }
            else
            {
                stateMachine.ChangeState(playerController.fallingState);
            }
        }
    }
}
