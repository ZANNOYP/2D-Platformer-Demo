using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 玩家碰撞检测
/// </summary>
public class PlayerCollision : MonoBehaviour
{
    // 地面层级
    public LayerMask groundLayerMask;
    // 平台层级
    public LayerMask platformLayerMask;
    // 墙层级
    public LayerMask wallLayerMask;
    // 是否触地
    private bool isGrounded;
    public bool IsGrounded => isGrounded;
    // 是否在平台上
    private bool platformed;
    public bool Platformed => platformed;
    // 当前触碰平台碰撞器
    private Collider2D hitCol;
    public Collider2D HitCol => hitCol;

    public Player player;
    // 上一帧玩家在不在地面或平台
    private bool wasGroundedOrPlatformed;
    // 左右是否贴着墙
    private bool isWall;
    public bool IsWall => isWall;
    // 左贴墙
    private bool leftTouchWall;
    public bool LeftTouchWall => leftTouchWall;
    // 右贴墙
    private bool rightTouchWall;
    public bool RightTouchWall => rightTouchWall;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        CheckGrounded();
        CheckWasGroundedOrPlatform();
        CheckPlatform();
        CheckWall();
    }

    /// <summary>
    /// 检查是否在地面
    /// </summary>
    private void CheckGrounded()
    {
        // 地面检测圆形中心
        Vector2 origin = new Vector2(player.Col.bounds.center.x, player.Col.bounds.min.y + 0.01f);
        // 地面检测圆形半径
        float circleRadius = 0.05f;
        // 检测脚底地面碰撞器
        isGrounded = Physics2D.OverlapCircle(origin, circleRadius, groundLayerMask);
    }
    /// <summary>
    /// 检查是否在平台上
    /// </summary>
    private void CheckPlatform()
    {
        // 下跳或者在地面时 不判断平台直接返回
        if (isGrounded || player.playerCondition.IsDropping) 
        {
            platformed = false; // 下跳期间不要判定平台
            return;
        }
        // 平台检测圆形中心
        Vector2 origin = new Vector2(player.Col.bounds.center.x, player.Col.bounds.min.y + 0.01f);
        // 平台检测圆形半径
        float circleRadius = 0.05f;
        // 检测脚底平台碰撞器
        hitCol = Physics2D.OverlapCircle(origin, circleRadius, platformLayerMask);
        // 根据是否有平台碰撞器 判断是否在平台上
        platformed = hitCol != null;
    }

    /// <summary>
    /// 检查上一帧玩家在不在地面
    /// </summary>
    private void CheckWasGroundedOrPlatform()
    {
        if (!wasGroundedOrPlatformed && (isGrounded || platformed)) 
        {
            player.playerCondition.ResetAirDashUse();
        }
        wasGroundedOrPlatformed = isGrounded || platformed;
    }

    /// <summary>
    /// 检查贴墙
    /// </summary>
    private void CheckWall()
    {
        Vector2 origin1 = new Vector2(player.Col.bounds.min.x, player.Col.bounds.center.y);
        Vector2 origin2 = new Vector2(player.Col.bounds.max.x, player.Col.bounds.center.y);
        Vector2 size = new Vector2(0.1f, player.Col.bounds.size.y * 0.9f);
        leftTouchWall = Physics2D.OverlapBox(origin1, size, 0, wallLayerMask);
        rightTouchWall = Physics2D.OverlapBox(origin2, size, 0, wallLayerMask);
        isWall = leftTouchWall || rightTouchWall;
    }
}
