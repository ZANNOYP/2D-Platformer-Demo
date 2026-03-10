using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 水平移动状态
/// </summary>
public class MoveState : PlayerHorizontalState
{
    public MoveState(Player player) : base(player)
    {
        
    }

    public override void LogicUpdate()
    {
        if (Mathf.Abs(player.Rb.velocity.x) <= 0.01f) 
        {
            player.stateMachine.ChangeHorizontalState(HorizontalState.Idle);
        }

        if (player.playerInput.DashInput)
        {
            if (player.playerCondition.CanDash)
            {
                player.playerInput.ResetDashInput();
                player.stateMachine.ChangeHorizontalState(HorizontalState.Dash);
                player.stateMachine.ChangeVerticalState(VerticalState.Dash);
            }
            player.playerInput.ResetDashInput();
        }
    }

    public override void PhysicsUpdate()
    {
        player.playerMovement.DoMove();
    }
}
