using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 玩家物理移动
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    // 玩家
    public Player player;
    // 跳跃时间
    private float jumpTime;
    // 小跳是否已用
    private bool jumpCutUsed = false;
    // 冲刺x方向速度
    private float dashVelocityX;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player.playerCondition.CanFall)
        {
            player.playerInput.ResetJumpReleased();
        }
    }

    /// <summary>
    /// 水平移动
    /// </summary>
    public void DoMove()
    {
        //计算左右移动加速度 有左右输入 且 在地面 设置为地面加速度， 不在地面 设置为 空气加速度， 没有左右输入 在地面 设置为 地面减速度，不在地面 设置为 空气减速度
        float accel = player.playerInput.MoveInput != 0 ? (player.playerCollision.IsGrounded ? player.playerAbility.Runtime.acceleration : player.playerAbility.Runtime.airAcceleration) : (player.playerCollision.IsGrounded ? player.playerAbility.Runtime.deceleration : player.playerAbility.Runtime.airDeceleration);
        // 渐变x轴速度 最大不超过 加速度*0.02s
        var v = player.Rb.velocity;
        v.x = Mathf.MoveTowards(v.x, player.playerInput.MoveInput * player.playerAbility.Runtime.moveSpeed, accel * Time.fixedDeltaTime);
        // 设置速度
        player.Rb.velocity = v;
    }


    /// <summary>
    /// 开始跳跃
    /// </summary>
    public void StartJump()
    {
        var v = player.Rb.velocity;
        v.y = player.playerAbility.Runtime.jumpSpeed;
        // 设置速度
        player.Rb.velocity = v;
        // 清空缓存
        player.playerInput.ResetJumpPressedBufferTimer();
        player.playerCondition.ConsumeJump();
        // 重置跳跃时间
        jumpTime = 0;
        jumpCutUsed = false;
    }

    /// <summary>
    /// 短跳
    /// </summary>
    public void SmallJump()
    {
        jumpTime += Time.deltaTime;
        var v = player.Rb.velocity;
        if (jumpCutUsed)
            return;
        // 没有松开跳跃按键
        if (!player.playerInput.JumpReleased || jumpTime < 0.03f)
        {
            return;
        } 
        v.y *= 0.5f;
        player.Rb.velocity = v;
        jumpCutUsed = true;
        player.playerInput.ResetJumpReleased();
    }

    /// <summary>
    /// 下落
    /// </summary>
    public void DoFall()
    {
        var v = player.Rb.velocity;
        // 每帧减少y轴速度
        v.y += player.playerAbility.Runtime.gravity * Time.fixedDeltaTime;
        // 设置速度
        player.Rb.velocity = v;
    }

    /// <summary>
    /// 站在地面、平台状态
    /// </summary>
    public void EnterGroundOrPlatform()
    {
        // 重置土狼定时器
        player.playerInput.ResetCoyoteTimer();
        // 重置跳跃次数
        player.playerCondition.ResetJump();
        // 重置在地面y轴速度
        if (player.Rb.velocity.y < 0)
        {
            // 设置速度
            player.Rb.velocity = new Vector2(player.Rb.velocity.x, 0);
        }
    }

    /// <summary>
    /// 下跳暂时忽略平台碰撞器协程
    /// </summary>
    /// <returns></returns>
    private IEnumerator DisableCollision()
    {
        player.playerCondition.SetIsDropping(true);
        player.playerInput.ResetDropJumpInput();
        Physics2D.IgnoreCollision(player.Col, player.playerCollision.HitCol, true);
        // 保存平台最小
        float startY = player.Col.bounds.min.y;
        float offsetY = 1f;
        float timer = 0f;
        float maxTime = 1f; // 最大持续时间，防止无限忽略碰撞
        while (timer < maxTime)
        {
            // 玩家已经下落一定距离了，认为离开平台
            if (player.Col.bounds.max.y < startY - offsetY) 
                break;
            timer += Time.deltaTime;
            yield return null;
        }
        Physics2D.IgnoreCollision(player.Col, player.playerCollision.HitCol, false);
        player.playerCondition.SetIsDropping(false);
    }

    /// <summary>
    /// 开始冲刺协程
    /// </summary>
    public void StartDash()
    {
        StartCoroutine(ContinueDash());
    }

    /// <summary>
    /// 冲刺逻辑
    /// </summary>
    public void DoDash()
    {
        var v = player.Rb.velocity;
        v.x = dashVelocityX;
        v.y = 0;
        // 设置速度
        player.Rb.velocity = v;
    }

    /// <summary>
    /// 冲刺结束重置速度
    /// </summary>
    public void EndDash()
    {
        var v = player.Rb.velocity;
        v.x = 0;
        // 设置速度
        player.Rb.velocity = v;
    }

    /// <summary>
    /// 冲刺保持协程
    /// </summary>
    /// <returns></returns>
    private IEnumerator ContinueDash()
    {
        player.playerCondition.SetIsDash(true);
        dashVelocityX = player.SpriteRenderer.flipX ? -player.playerAbility.Runtime.dashSpeed : player.playerAbility.Runtime.dashSpeed;
        yield return new WaitForSeconds(player.playerAbility.Runtime.dashTime);
        player.playerCondition.SetIsDash(false);
        dashVelocityX = 0;
    }
    /// <summary>
    /// 开始墙跳
    /// </summary>
    public void StartWallJump()
    {
        Vector2 v;
        v = new Vector2(player.playerCollision.LeftTouchWall ? player.playerAbility.Runtime.wallJumpVelocityX : -player.playerAbility.Runtime.wallJumpVelocityX, player.playerAbility.Runtime.wallJumpVelocityY);
        // 设置速度
        player.Rb.velocity = v;
    }

    /// <summary>
    /// 停止移动
    /// </summary>
    public void StopMove()
    {
        player.Rb.velocity = Vector2.zero;
    }
    /// <summary>
    /// 开启忽略平台碰撞器协程
    /// </summary>
    public void StartDisableCollision()
    {
        StartCoroutine(DisableCollision());
    }
    /// <summary>
    /// 重置玩家位置
    /// </summary>
    public void ResetPos()
    {
        player.transform.position = Vector2.zero;
    }
}
