using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 水平状态枚举
/// </summary>
public enum HorizontalState
{
    /// <summary>
    /// 水平待机
    /// </summary>
    Idle,
    /// <summary>
    /// 水平移动
    /// </summary>
    Move,
    /// <summary>
    /// 水平冲刺
    /// </summary>
    Dash,
    /// <summary>
    /// 水平解锁能力
    /// </summary>
    Unlock,
}
/// <summary>
/// 垂直状态枚举
/// </summary>
public enum VerticalState
{
    /// <summary>
    /// 垂直待机
    /// </summary>
    Idle,
    /// <summary>
    /// 上跳
    /// </summary>
    Jump,
    /// <summary>
    /// 下落
    /// </summary>
    Fall,
    /// <summary>
    /// 垂直冲刺
    /// </summary>
    Dash,
    /// <summary>
    /// 爬墙
    /// </summary>
    WallJump,
    /// <summary>
    /// 能力解锁
    /// </summary>
    Unlock
}

/// <summary>
/// 玩家状态机
/// </summary>
public class PlayerStateMachine
{
    // 当前水平方向状态
    private PlayerHorizontalState currentHorizontalState;
    // 当前垂直方向状态
    private PlayerVerticalState currentVerticalState;
    // 水平状态字典
    private Dictionary<HorizontalState, PlayerHorizontalState> horizontalStates = new Dictionary<HorizontalState, PlayerHorizontalState>();
    // 垂直状态字典
    private Dictionary<VerticalState, PlayerVerticalState> verticalStates = new Dictionary<VerticalState, PlayerVerticalState>();

    public PlayerStateMachine(Player player)
    {
        horizontalStates = new Dictionary<HorizontalState, PlayerHorizontalState>()
        {
            {HorizontalState.Idle, new IdleHorizontalState(player) },
            {HorizontalState.Move, new MoveState(player) },
            {HorizontalState.Dash, new DashHorizontalState(player) },
            {HorizontalState.Unlock, new UnlockHorizontalState(player) },
        };
        verticalStates = new Dictionary<VerticalState, PlayerVerticalState>()
        {
            {VerticalState.Idle, new IdleVerticalState(player) },
            {VerticalState.Jump, new JumpState(player) },
            {VerticalState.Fall, new FallState(player) },
            {VerticalState.Dash, new DashVerticalState(player) },
            {VerticalState.WallJump, new WallJumpState(player) },
            {VerticalState.Unlock, new UnlockVerticalState(player) },
        };
        currentHorizontalState = horizontalStates[HorizontalState.Idle];
        currentVerticalState = verticalStates[VerticalState.Idle];
    }

    /// <summary>
    /// 状态切换逻辑每帧执行
    /// </summary>
    public void LogicUpdate()
    {
        currentHorizontalState.LogicUpdate();
        currentVerticalState.LogicUpdate();
    }

    /// <summary>
    /// 物理运动每帧执行
    /// </summary>
    public void PhysicsUpdate()
    {
        currentHorizontalState.PhysicsUpdate();
        currentVerticalState.PhysicsUpdate();
    }

    /// <summary>
    /// 改变水平方向状态
    /// </summary>
    /// <param name="newState"></param>
    public void ChangeHorizontalState(HorizontalState newState)
    {
        if (horizontalStates[newState] == currentHorizontalState) return;

        currentHorizontalState.Exit();
        currentHorizontalState = horizontalStates[newState];
        currentHorizontalState.Enter();
    }

    /// <summary>
    /// 改变垂直方向状态
    /// </summary>
    /// <param name="newState"></param>
    public void ChangeVerticalState(VerticalState newState)
    {
        if (verticalStates[newState] == currentVerticalState) return;

        currentVerticalState.Exit();
        currentVerticalState = verticalStates[newState];
        currentVerticalState.Enter();
    }
}
