using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 玩家状态切换条件类
/// </summary>
public class PlayerCondition
{
    // 玩家
    public Player player;
    // 可以跳跃
    public bool CanJump => player.playerInput.IsCoyote || jumpCount < player.playerAbility.Runtime.maxJumpCount;// 改最大跳跃次数
    // 可以下落
    public bool CanFall => player.Rb.velocity.y <= 0;
    // 可以从下落到待机
    public bool CanFallToIdle => player.playerCollision.IsGrounded || player.playerCollision.Platformed;
    // 可以下跳
    public bool CanDropJump => player.playerCollision.Platformed && !isDropping;
    // 可以冲刺
    public bool CanDash => !isDash && airDashRemaining > 0 && player.playerAbility.UnlockDash;// 加锁 解锁能力
    // 可以从待机到下落
    public bool CanIdleToFall => !player.playerCollision.IsGrounded && !player.playerCollision.Platformed;
    // 可以墙跳
    public bool CanWallJump => player.playerCollision.IsWall && player.playerInput.JumpPressed && player.playerAbility.UnlockWallJump;// 加锁 解锁能力
    // 可以解锁能力
    public bool CanUnlockAbility => TipInputPanel.Instance.IsShow && !isUnlock;

    // 当前跳跃次数
    private int jumpCount;
    public int JumpCount => jumpCount;
    // 下跳状态
    private bool isDropping;
    public bool IsDropping => isDropping;
    // 是否在冲刺状态
    private bool isDash;
    public bool IsDash => isDash;
    // 空中冲刺是否已使用
    private int airDashRemaining;
    private int maxAirDash = 1;
    // 是否正在解锁能力
    private bool isUnlock;


    public PlayerCondition(Player player)
    {
        this.player = player;
    }
    /// <summary>
    /// 跳跃次数累加
    /// </summary>
    public void ConsumeJump()
    {
        jumpCount++;
    }
    /// <summary>
    /// 重置跳跃次数
    /// </summary>
    public void ResetJump()
    {
        jumpCount = 0;
    }
    /// <summary>
    /// 设置下落状态
    /// </summary>
    /// <param name="isDropping"></param>
    public void SetIsDropping(bool isDropping)
    {
        this.isDropping = isDropping;
    }
    /// <summary>
    /// 设置冲刺状态
    /// </summary>
    /// <param name="isDash"></param>
    public void SetIsDash(bool isDash)
    {
        this.isDash = isDash;
    }

    /// <summary>
    /// 空中冲刺使用状态更新
    /// </summary>
    public void AirDashUse()
    {
        airDashRemaining--;
    }

    /// <summary>
    /// 空中冲刺重置
    /// </summary>
    public void ResetAirDashUse()
    {
        airDashRemaining = maxAirDash;
    }

    /// <summary>
    /// 设置当前能力解锁状态
    /// </summary>
    /// <param name="isUnlock"></param>
    public void SetIsUnlock(bool isUnlock)
    {
        this.isUnlock = isUnlock;
    }

}
