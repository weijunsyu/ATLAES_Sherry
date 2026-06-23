using UnityEngine;

public class PlayerInitActionState : IState
{
    public enum CharacterPositionState
    {
        Undefined,
        Standing,
        Crouching,
        Airbourne
    }

    private PlayerStateController playerController = null;
    private StateMachine stateMachine = null;
    private MovementController movementController = null;
    private PlayerActionController actionController = null;
    private AnimationController animationController = null;

    private PlayerAnimations animations = null;
    private Coroutine animate = null;


    private WeaponType weapon = WeaponType.NONE;
    private IState prevState = null;
    private CharacterPositionState startingPosition = CharacterPositionState.Undefined;


    public PlayerInitActionState(PlayerStateController playerController, StateMachine stateMachine)
    {
        this.playerController = playerController;
        this.stateMachine = stateMachine;

        movementController = playerController.movementController;
        actionController = playerController.actionController;
        animationController = playerController.animationController;
        animations = (PlayerAnimations)animationController.animationsList;
        animate = animationController.animate;
    }

    public void Enter()
    {
        SetStateParams();
        playerController.stateMachine.PopState(); // Remove self from the stateMachine
    }

    public void ExecuteLogic()
    {

    }

    public void ExecutePhysics()
    {
        //HandleInputOnce(playerController.playerInputData);
        //getting hit, and dying
    }
    public void Exit()
    {
        if (animate != null)
        {
            animationController.StopAnimation(ref animate);
        }

        playerController.isInCombat = true;
        playerController.combatTimer = 0;
        
        playerController.playerInputData.ResetComboBuffer(); //Reset the combo buffer
    }

    private void SetStateParams()
    {
        startingPosition = GetStartingPosition();

        weapon = playerController.playerCharacterData.GetPrimaryWeapon();
        prevState = stateMachine.PeekPreviousState(); // used for evaluating charged attacks and crouched attacks
        
        switch (startingPosition)
        {
            case CharacterPositionState.Undefined:
                // If undefined then something is wrong
                Debug.LogError("Character state at setParams check is undefined in initActionState");
                break;
            case CharacterPositionState.Airbourne:
                break;
            case CharacterPositionState.Crouching:
                break;
            case CharacterPositionState.Standing:
                break;
        } 

        switch (weapon) // determine what sets of actions to use
        {
            case WeaponType.UNARMED:
                if (movementController.IsAirborne()) // action is airbourne
                {

                }
                // action is crouched
                else if (prevState == playerController.crouchingState || prevState == playerController.crouchingGuardState)
                {

                }
                else // action is standing
                {

                }
                break;
            case WeaponType.MAGIC:

                break;
            case WeaponType.GUN:

                break;
            case WeaponType.KATANA:

                break;
            case WeaponType.SWORD:

                break;
            case WeaponType.GREATSWORD:

                break;
            case WeaponType.DAGGER:

                break;
            case WeaponType.SPEAR:

                break;
            case WeaponType.NAGINATA:

                break;
            case WeaponType.CUBE:

                break;
            default:
                Debug.LogError("Unreachable Default case reached in PlayerLightState Script @ SetStateParams()");
                break;
        }
    }

    private CharacterPositionState GetStartingPosition()
    {
        if (movementController.IsAirborne())
        {
            return CharacterPositionState.Airbourne;
        }
        else if (prevState == playerController.crouchingGuardState || prevState == playerController.crouchingState)
        {
            return CharacterPositionState.Crouching;
        }
        else
        {
            return CharacterPositionState.Standing;
        }
    }

    /* private IState DetermineStateEnding()
    {
        IState prevState = stateMachine.PeekPreviousState();

        if (AdvancedMovement.CanStand(movementController))
        {
            if (prevState == playerController.crouchingState)
            {
                return prevState;
            }
            else if (prevState == playerController.crouchingGuardState)
            {
                return prevState;
            }
            else if (prevState == playerController.standingGuardState)
            {
                return prevState;
            }
            else if (prevState == playerController.walkingState)
            {
                return playerController.standingGuardState;
            }
            else if (movementController.IsAirborne())
            {
                return playerController.fallingState;
            }
            else // default
            {
                return playerController.standingState;
            }
        }
        else // if there is no room above the player's head
        {
            return playerController.crouchingState; // crouch
        }
    } */
}
