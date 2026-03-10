using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 玩家运行时数据
/// </summary>
public class PlayerRuntimeData
{
    [Header("移动")]
    // 移动速度
    public float moveSpeed;
    // 地面加速度
    public float acceleration;
    // 地面减速度
    public float deceleration;
    // 空气加速度
    public float airAcceleration;
    // 空气减速度
    public float airDeceleration;
    // 冲刺速度
    public float dashSpeed;
    // 冲刺时间
    public float dashTime;

    [Header("跳跃")]
    // 跳跃y轴最大初速度
    public float jumpSpeed;
    // 跳跃y轴最小初速度
    public float minJumpSpeed;
    // 重力加速度
    public float gravity;
    // 跳跃按下缓存时间
    public float jumpPressedBufferTime;
    // 跳跃松开缓存时间
    public float jumpReleasedBufferTime;
    // 跳跃土狼时间
    public float coyoteTime;
    // 最大跳跃次数
    public int maxJumpCount;
    // 墙跳x初速度
    public float wallJumpVelocityX;
    // 墙跳y初速度
    public float wallJumpVelocityY;
}
