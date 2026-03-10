using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 玩家移动数据
/// </summary>
[CreateAssetMenu(menuName ="Config/Player Movement Data")]
public class PlayerMovementData : ScriptableObject
{
    [Header("移动")]
    // 移动速度
    public float moveSpeed = 8f;
    // 地面加速度
    public float acceleration = 40f;
    // 地面减速度
    public float deceleration = 140f;
    // 空气加速度
    public float airAcceleration = 10f;
    // 空气减速度
    public float airDeceleration = 50f;
    // 冲刺速度
    public float dashSpeed = 50f;
    // 冲刺时间
    public float dashTime = 0.5f;

    [Header("跳跃")]
    // 跳跃y轴最大初速度
    public float jumpSpeed = 8f;
    // 跳跃y轴最小初速度
    public float minJumpSpeed = 3f;
    // 重力加速度
    public float gravity = -10f;
    // 跳跃按下缓存时间
    public float jumpPressedBufferTime = 0.1f;
    // 跳跃松开缓存时间
    public float jumpReleasedBufferTime = 0.1f;
    // 跳跃土狼时间
    public float coyoteTime = 0.1f;
    // 最大跳跃次数
    public int maxJumpCount = 2;
    // 墙跳x初速度
    public float wallJumpVelocityX = 5f;
    // 墙跳y初速度
    public float wallJumpVelocityY = 5f;
}
