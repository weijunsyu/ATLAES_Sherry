using UnityEngine;

public class PlayerSlidingState : IState
{
    private const float PLAYER_AIR_MOVE_SPEED = 5.0f;
    private static readonly float[] SLIDE_TIMES = { 0.25f, 0.25f };

    private PlayerStateController playerController = null;
    private StateMachine stateMachine = null;
    private MovementController movementController = null;
    private AnimationController animationController = null;

    private PlayerAnimations animations = null;
    private Coroutine animate = null;

    public PlayerSlidingState(PlayerStateController playerController, StateMachine stateMachine)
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
        playerController.canAirDash = true;

        RunAnimation();

        playerController.weapons.isSliding = true;

        BasicMovement.StopHorizontal(movementController);
    }
    public void ExecuteLogic()
    {

    }
    public void ExecutePhysics()
    {
        AdvancedMovement.Slide(movementController, GameConstants.WALL_SLIDE_MAX_DROP_SPEED);
        
        if (playerController.HandleSlideCheck()) // is sliding
        {
            if (!movementController.IsAirborne())
            {
                stateMachine.ChangeState(playerController.standingState);
            }
        }
        else // is not sliding
        {
            stateMachine.ChangeState(playerController.fallingState);
            return;
        }

        playerController.HandleAirborneMoveInput(PLAYER_AIR_MOVE_SPEED);
        HandleInputOnce(playerController.playerInputData);
    }
    public void Exit()
    {
        if (animate != null)
        {
            animationController.StopAnimation(ref animate);
        }

        playerController.weapons.isSliding = false;
        playerController.playerInputData.ResetInputTokens();
    }
    private void HandleInputOnce(PlayerInputData inputData)
    {
        if (inputData.inputTokens[6]) // Jump
        {
            inputData.EatInputToken(6);
            stateMachine.ChangeState(playerController.slidingJumpState);
        }
    }

    private void RunAnimation()
    {
        animationController.RunAnimation(animations.slide, SLIDE_TIMES, ref animate, true);
    }
}
