using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallJumpState : PlayerVerticalState
{
    public WallJumpState(Player player) : base(player)
    {

    }

    public override void Enter()
    {
        player.playerMovement.StartWallJump();
    }

    public override void LogicUpdate()
    {
        if (!player.playerCollision.IsWall)
        {
            player.stateMachine.ChangeVerticalState(VerticalState.Fall);
        }
    }
}
