using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AirAxeKickState : IState
{
    private PlayerStateController playerController = null;
    private StateMachine stateMachine = null;
    private MovementController movementController = null;
    private PlayerActionController actionController = null;
    private AnimationController animationController = null;

    private PlayerAnimations animations = null;
    private Coroutine animate = null;

    public AirAxeKickState(PlayerStateController playerController, StateMachine stateMachine)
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

    }
    public void ExecuteLogic()
    {

    }
    public void ExecutePhysics()
    {

    }
    public void Exit()
    {

    }
}
