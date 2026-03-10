using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 玩家水平方向状态
/// </summary>
public abstract class PlayerHorizontalState
{
    protected Player player;
    public PlayerHorizontalState(Player player)
    {
        this.player = player;
    }
    /// <summary>
    /// 进入状态
    /// </summary>
    public virtual void Enter() { }
    /// <summary>
    /// 状态机逻辑
    /// </summary>
    public virtual void LogicUpdate() { }
    /// <summary>
    /// 物理逻辑
    /// </summary>
    public virtual void PhysicsUpdate() { }
    /// <summary>
    /// 退出状态
    /// </summary>
    public virtual void Exit() { }
}
