using UnityEngine;

public class PlayerStandingState : IState
{
    private static readonly float[] IDLE_TIMES = { 0.8f, 0.8f };

    private PlayerStateController playerController = null;
    private StateMachine stateMachine = null;
    private MovementController movementController = null;
    private AnimationController animationController = null;

    private PlayerAnimations animations = null;
    private Coroutine animate = null;

    private double timeInSeconds = 0d;

    public PlayerStandingState(PlayerStateController playerController, StateMachine stateMachine)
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

        if (HandlePreInputs())
        {
            return;
        }
        WeaponType weapon = playerController.playerCharacterData.GetPrimaryWeapon();
        if (playerController.isInCombat && weapon != WeaponType.NONE)
        {
            stateMachine.ChangeState(playerController.combatIdleState);
            return;
        }

        animationController.RunAnimation(animations.idle, IDLE_TIMES, ref animate, true);

        AdvancedMovement.Stand(movementController);
        movementController.SetPhysicsMaterialSlope(movementController.IsOnSlope());

        if (stateMachine.PeekPreviousState() == playerController.fallingState)
        {
            BasicMovement.StopHorizontal(movementController);
        }
        else
        {
            BasicMovement.StopHorizontal(movementController, true);
        }

        if (playerController.jumpInputBuffer)
        {
            playerController.jumpInputBuffer = false;
            stateMachine.ChangeState(playerController.jumpingState);
            return;
        }
    }
    public void ExecuteLogic()
    {
        timeInSeconds += Time.deltaTime;
        if (timeInSeconds >= GameConstants.STATE_CHARGE_UP_TIME)
        {
            playerController.standingChargeTimer = 0;
            playerController.isChargedStanding = true;
        }
    }
    public void ExecutePhysics()
    {
        BasicMovement.StopHorizontal(movementController);

        if (movementController.IsAirborne())
        {
            stateMachine.ChangeState(playerController.fallingState);
            return;
        }

        TurnAndMove();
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
            stateMachine.ChangeState(playerController.standingGuardState);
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

    private void TurnAndMove()
    {
        if (playerController.playerInputData.pressedInputs[1]) // right
        {
            stateMachine.ChangeState(playerController.movingState);
            return;
        }
        else if (playerController.playerInputData.pressedInputs[2]) // left
        {
            stateMachine.ChangeState(playerController.movingState);
            return;
        }
    }
    private bool HandlePreInputs()
    {
        if (playerController.playerInputData.pressedInputs[3]) // Crouch
        {
            stateMachine.ChangeState(playerController.crouchingState);
            return true;
        }
        if (playerController.playerInputData.pressedInputs[5]) // Guard
        {
            stateMachine.ChangeState(playerController.standingGuardState);
            return true;
        }

        return false;
    }
}
