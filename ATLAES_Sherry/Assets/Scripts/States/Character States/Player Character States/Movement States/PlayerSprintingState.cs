using UnityEngine;

public class PlayerSprintingState : IState
{
    private const float PLAYER_SPRINT_SPEED = 10f;
    private static readonly float[] SPRINT_TIMES = { 0.082f, 0.082f, 0.082f, 0.082f, 0.082f, 0.082f };

    private PlayerStateController playerController = null;
    private StateMachine stateMachine = null;
    private MovementController movementController = null;
    private AnimationController animationController = null;

    private PlayerAnimations animations = null;
    private Coroutine animate = null;


    public PlayerSprintingState(PlayerStateController playerController, StateMachine stateMachine)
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
        animationController.RunAnimation(animations.sprint, SPRINT_TIMES, ref animate, true);
        //SpecialMovement.Sprint(movementController);
    }
    public void ExecuteLogic()
    {

    }
    public void ExecutePhysics()
    {
        if (movementController.IsAirborne()) // if airborne
        {
            stateMachine.ChangeState(playerController.fallingState); // Go to falling state
            return;
        }
        HandleMovement(PLAYER_SPRINT_SPEED);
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
            if (primaryWeapon != WeaponType.NONE)
            {
                stateMachine.ChangeState(playerController.initActionState);
            }
        }
        else if (inputData.inputTokens[10]) // Heavy
        {
            inputData.EatInputToken(10);
            if (primaryWeapon != WeaponType.NONE)
            {
                stateMachine.ChangeState(playerController.initActionState);
            }
        }
        else if (inputData.inputTokens[6]) // Jump
        {
            inputData.EatInputToken(6);
            if (AdvancedMovement.CanStand(movementController)) // If can stand
            {
                IState prevState = stateMachine.PeekPreviousState();
                if (prevState == playerController.crouchingState)
                {
                    // If prev state was crouching, skip airborne check
                    stateMachine.ChangeState(playerController.jumpingState);
                }
                else if (!movementController.IsAirborne())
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

    private void HandleMovement(float speed)
    {
        if (!playerController.playerInputData.pressedInputs[7]) // If player let go of dash button
        {
            stateMachine.ChangeState(playerController.sprintRecoveryState);
        }
        else
        {
            BasicMovement.MoveForwards(movementController, speed);
        }
    }
}
