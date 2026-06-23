using UnityEngine;

public class PlayerSlidingJumpState : IState
{
    private const float PLAYER_SIDING_JUMP_VELOCITY = 7.9225f;
    private const float PLAYER_SLIDING_JUMP_FORWARDS_VELOCITY = 5.0f;
    private const double PLAYER_SLIDE_JUMP_DURATION = 0.1d;

    private PlayerStateController playerController = null;
    private StateMachine stateMachine = null;
    private MovementController movementController = null;
    private AnimationController animationController = null;

    private PlayerAnimations animations = null;

    private double timeInSeconds = 0d;
    private bool isFacingRight = false;

    public PlayerSlidingJumpState(PlayerStateController playerController, StateMachine stateMachine)
    {
        this.playerController = playerController;
        this.stateMachine = stateMachine;

        movementController = playerController.movementController;
        animationController = playerController.animationController;
        animations = (PlayerAnimations)animationController.animationsList;
    }

    public void Enter()
    {
        timeInSeconds = 0;
        isFacingRight = movementController.IsFacingRight();

        animationController.SetSprite(animations.slideJump[0]);
        
        HandleHorizontalVelocity(PLAYER_SLIDING_JUMP_FORWARDS_VELOCITY);
        BasicMovement.Jump(movementController, PLAYER_SIDING_JUMP_VELOCITY);
    }
    public void ExecuteLogic()
    {
        timeInSeconds += Time.deltaTime;
    }
    public void ExecutePhysics()
    {
        if (!movementController.IsAirborne())
        {
            stateMachine.ChangeState(playerController.standingState);
        }

        // If falling or finished jump
        if (movementController.GetVelocity().y <= 0 || 
            timeInSeconds > PLAYER_SLIDE_JUMP_DURATION)
        {
            HandleTurnOnExit();
            stateMachine.ChangeState(playerController.fallingState);
            return;
        }
        
    }
    public void Exit()
    {
        playerController.playerInputData.ResetInputTokens();
    }
    private void HandleTurnOnExit()
    {
        if (playerController.playerInputData.pressedInputs[1] == true) // right
        {
            BasicMovement.FaceRight(movementController);
        }
        else if (playerController.playerInputData.pressedInputs[2] == true) // left
        {
            BasicMovement.FaceLeft(movementController);
        }
    }
    private void HandleHorizontalVelocity(float speed)
    {
        if (isFacingRight)
        {
            //jump left
            BasicMovement.Strafe(movementController, -speed);
        }
        else
        {
            //jump right
            BasicMovement.Strafe(movementController, speed);
        }
    }
}
