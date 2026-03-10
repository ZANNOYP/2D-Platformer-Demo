using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
/// <summary>
/// 垂直待机状态
/// </summary>
public class IdleVerticalState : PlayerVerticalState
{
    public IdleVerticalState(Player player) : base(player)
    {
        
    }

    public override void Enter()
    {
        player.playerMovement.EnterGroundOrPlatform();
    }

    public override void LogicUpdate()
    {
        // 下跳有输入
        if (player.playerInput.DropJumpInput)
        {
            // 可以下跳
            if (player.playerCondition.CanDropJump)
            {
                player.playerInput.ResetJumpPressedBufferTimer();
                player.playerMovement.StartDisableCollision();
            }
            // 清空输入
            player.playerInput.ResetDropJumpInput();

        }

        if (player.playerInput.JumpPressed)
        {
            if (player.playerCondition.CanJump && !player.playerInput.DropJumpInput) 
            {
                player.stateMachine.ChangeVerticalState(VerticalState.Jump);
            }
        }
        

        if (player.playerCondition.CanIdleToFall) 
        {
            player.stateMachine.ChangeVerticalState(VerticalState.Fall);
        }

        if (player.playerInput.GetAbilityInput)
        {
            if (player.playerCondition.CanUnlockAbility)
            {
                Debug.Log("能力解锁");
                player.playerInput.ResetGetAbilityInput();
                player.stateMachine.ChangeVerticalState(VerticalState.Unlock);
                player.stateMachine.ChangeHorizontalState(HorizontalState.Unlock);
            }
            player.playerInput.ResetGetAbilityInput();
        }
        
    }
}
