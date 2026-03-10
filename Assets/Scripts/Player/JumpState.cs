using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 上升跳跃状态
/// </summary>
public class JumpState : PlayerVerticalState
{
    public JumpState(Player player) : base(player)
    {

    }

    public override void Enter()
    {
        player.playerMovement.StartJump();
    }

    public override void LogicUpdate()
    {
        // 下落
        if (player.playerCondition.CanFall)
        {
            player.stateMachine.ChangeVerticalState(VerticalState.Fall);
        }
        // 小跳
        player.playerMovement.SmallJump();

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
                player.playerMovement.StartJump();
            }
        }


    }

    public override void PhysicsUpdate()
    {
        player.playerMovement.DoFall();
    }

}
