using UnityEngine;

public class PlayerDashingState : IState
{
    public const float PLAYER_DASH_SPEED = 12f;
    public const double PLAYER_DASH_EXECUTE = 0.2d;
    public const double PLAYER_DASH_RECOVERY = 0.15d;
    public const double PLAYER_DASH_TOTAL = PLAYER_DASH_EXECUTE + PLAYER_DASH_RECOVERY;
    public static readonly float[] DASH_TIMES = { 0.05f, 0.02f, 0.02f, 0.08f, 0.03f };
    
    private PlayerStateController playerController = null;
    private StateMachine stateMachine = null;
    private MovementController movementController = null;
    private AnimationController animationController = null;

    private PlayerAnimations animations = null;
    private Coroutine animate = null;

    private double timeInSeconds = 0d;
    private bool canSprint = true;

    public PlayerDashingState(PlayerStateController playerController, StateMachine stateMachine)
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
        canSprint = true;
        playerController.canAirDash = false;
        timeInSeconds = 0;

        animationController.RunAnimation(animations.dash, DASH_TIMES, ref animate, false);
        AdvancedMovement.Crouch(movementController);
    }
    public void ExecuteLogic()
    {
        UpdateSprintState();
        timeInSeconds += Time.deltaTime;
    }
    public void ExecutePhysics()
    {
        if (timeInSeconds >= PLAYER_DASH_EXECUTE) // If dash is over
        {
            HandleDashStop();
        }
        else // Dash is not over
        {
            HandleDashMove();
            HandleInputOnce(playerController.playerInputData);
        }

        //handle falling, getting hit, and dying
    }
    public void Exit()
    {
        if (animate != null)
        {
            animationController.StopAnimation(ref animate);
        }

        BasicMovement.StopHorizontal(movementController);
        AdvancedMovement.Stand(movementController);
        playerController.playerInputData.ResetInputTokens();
    }
    private void HandleInputOnce(PlayerInputData inputData)
    {
        WeaponType primaryWeapon = playerController.playerCharacterData.GetPrimaryWeapon();

        if (inputData.inputTokens[8]) // Light
        {
            inputData.EatInputToken(8);
            if (primaryWeapon != WeaponType.NONE)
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
            if (!movementController.IsAirborne() && AdvancedMovement.CanStand(movementController))
            {
                stateMachine.ChangeState(playerController.jumpingState);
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
    private void HandleDashMove()
    {
        SpecialMovement.DashMove(movementController, PLAYER_DASH_SPEED);
    }
    private void HandleDashStop()
    {
        BasicMovement.StopAll(movementController);
        playerController.playerInputData.EatInputToken(7); // remove dash input token if present
        if (movementController.IsAirborne()) // if in the air
        {
            if (AdvancedMovement.CanStand(movementController))
            {
                stateMachine.ChangeState(playerController.fallingState); // fall
            }
            else
            {
                stateMachine.ChangeState(playerController.crouchingState); // crouch
            }
        }
        else if (AdvancedMovement.CanStand(movementController))// else if on the ground and can stand
        {
            BasicMovement.StopHorizontal(movementController);
            if (canSprint) // If player can sprint
            {
                stateMachine.ChangeState(playerController.sprintingState); // sprint
            }
            else if (timeInSeconds >= PLAYER_DASH_TOTAL) // if recovery is over
            {
                if (playerController.playerInputData.pressedInputs[3]) // if holding down (crouch)
                {
                    stateMachine.ChangeState(playerController.crouchingState); // crouch
                }
                else // if not holding down
                {
                    stateMachine.ChangeState(playerController.standingState); // stand
                }
            }
        }
        else
        {
            stateMachine.ChangeState(playerController.crouchingState); // crouch
        }
        return;
    }

    private void UpdateSprintState()
    {
        if (!playerController.playerInputData.pressedInputs[7])
        {
            canSprint = false;
        }
    }
}
