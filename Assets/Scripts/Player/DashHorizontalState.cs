using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DashHorizontalState : PlayerHorizontalState
{
    public DashHorizontalState(Player player) : base(player)
    {

    }

    public override void Enter()
    {
        player.playerMovement.StartDash();
        if (!player.playerCollision.IsGrounded && !player.playerCollision.Platformed)
        {
            player.playerCondition.AirDashUse();
        }
    }

    public override void Exit()
    {
        player.playerMovement.EndDash();
    }

    public override void LogicUpdate()
    {
        if (!player.playerCondition.IsDash)
        {
            player.stateMachine.ChangeHorizontalState(HorizontalState.Idle);
        }
    }

    public override void PhysicsUpdate()
    {
        player.playerMovement.DoDash();
    }
}
