using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
/// <summary>
/// 水平待机状态
/// </summary>
public class IdleHorizontalState : PlayerHorizontalState
{
    public IdleHorizontalState(Player player) : base(player)
    {
        
    }

    public override void LogicUpdate()
    {
        if (Mathf.Abs(player.playerInput.MoveInput) > 0.1f) 
        {
            player.stateMachine.ChangeHorizontalState(HorizontalState.Move);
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
}
