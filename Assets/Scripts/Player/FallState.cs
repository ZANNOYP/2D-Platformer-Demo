using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 落下逻辑
/// </summary>
public class FallState : PlayerVerticalState
{
    public FallState(Player player) : base(player)
    {
        
    }

    public override void LogicUpdate()
    {
        // 落地
        if (player.playerCondition.CanFallToIdle)
        {
            player.stateMachine.ChangeVerticalState(VerticalState.Idle);
        }

        // 爬墙
        if (player.playerCondition.CanWallJump)
        {
            player.stateMachine.ChangeVerticalState(VerticalState.WallJump);
        }

        // 多段跳
        if (player.playerInput.JumpPressed)
        {
            if (player.playerCondition.CanJump)
            {
                player.stateMachine.ChangeVerticalState(VerticalState.Jump);
            }
        }
    }

    public override void PhysicsUpdate()
    {
        player.playerMovement.DoFall();
    }
}
