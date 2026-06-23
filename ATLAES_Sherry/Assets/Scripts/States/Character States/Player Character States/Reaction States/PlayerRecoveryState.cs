using UnityEngine;

public class PlayerRecoveryState : IState
{
    private PlayerStateController playerController = null;
    private StateMachine stateMachine = null;
    private MovementController movementController = null;
    private AnimationController animationController = null;

    private PlayerAnimations animations = null;
    private Coroutine animate = null;

    public PlayerRecoveryState(PlayerStateController playerController, StateMachine stateMachine)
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
        RunAnimation();

        BasicMovement.StopHorizontal(movementController);
        AdvancedMovement.Crouch(movementController);
    }
    public void ExecuteLogic()
    {

    }
    public void ExecutePhysics()
    {
       
    }
    public void Exit()
    {
        if (animate != null)
        {
            animationController.StopAnimation(ref animate);
        }
    }
    private void HandleInput(PlayerInputData inputData)
    {

    }
    private void RunAnimation()
    {
        WeaponType primaryWeapon = playerController.playerCharacterData.GetPrimaryWeapon();

        if (primaryWeapon == WeaponType.NONE)
        {
            animationController.SetSprite(animations.crouch[0]);
        }
        if (primaryWeapon == WeaponType.UNARMED)
        {
            animationController.SetSprite(animations.uCrouchGuard[0]);
        }
        else
        {
            animationController.SetSprite(animations.crouch[0]);
        }
    }
}
