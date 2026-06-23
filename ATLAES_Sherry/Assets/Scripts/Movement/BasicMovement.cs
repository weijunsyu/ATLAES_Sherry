using UnityEngine;

public static class BasicMovement // Jumping, Moving, Stoping
{
    public static void FaceRight(MovementController movementController)
    {
        if (!movementController.IsFacingRight())
        {
            TurnAround(movementController);
        }
    }
    public static void FaceLeft(MovementController movementController)
    {
        if (movementController.IsFacingRight())
        {
            TurnAround(movementController);
        }
    }
    public static void TurnAround(MovementController movementController)
    {
        movementController.Turn();
    }
    public static void Jump(MovementController movementController, float linearVelocity)
    {
        movementController.SetVertical(linearVelocity);
    }
    public static void Strafe(MovementController movementController, float linearVelocity, bool sliding=true)
    {
        if (sliding && !movementController.IsAirborne() && movementController.IsOnSlope())
        {
            movementController.MoveOnSlope(linearVelocity);
        }
        else
        {
            movementController.SetHorizontal(linearVelocity);
        }
    }
    public static void MoveForwards(MovementController movementController, float linearSpeed, bool sliding = true)
    {
        if (movementController.IsFacingRight())
        {
            Strafe(movementController, linearSpeed, sliding);
        }
        else
        {
            Strafe(movementController, -linearSpeed, sliding);
        }
    }
    public static void MoveBackwards(MovementController movementController, float linearSpeed, bool sliding = true)
    {
        if (movementController.IsFacingRight())
        {
            Strafe(movementController, -linearSpeed, sliding);
        }
        else
        {
            Strafe(movementController, linearSpeed, sliding);
        }
    }
    public static void Move(MovementController movementController, float linearVelocity, bool sliding = true)
    {
        if (linearVelocity > 0) //move to the right
        {
            FaceRight(movementController);
        }
        else if (linearVelocity < 0) //move to left
        {
            FaceLeft(movementController);
        }
        Strafe(movementController, linearVelocity, sliding);
    }
    public static void StopHorizontal(MovementController movementController, bool sliding = false)
    {
        if(sliding && movementController.IsOnSlope())
        {
            StopVertical(movementController);
        }
        movementController.SetHorizontal(0);
    }
    public static void StopVertical(MovementController movementController)
    {
        movementController.SetVertical(0);
        movementController.NegateGravity();
    }
    public static void StopAll(MovementController movementController)
    {
        StopHorizontal(movementController);
        StopVertical(movementController);
    }
}
