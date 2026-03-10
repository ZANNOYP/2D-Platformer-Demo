using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 能力枚举
/// </summary>
public enum AbilityTypes
{
    /// <summary>
    /// 二段跳
    /// </summary>
    DoubleJump,
    /// <summary>
    /// 冲刺
    /// </summary>
    Dash,
    /// <summary>
    /// 墙跳
    /// </summary>
    WallJump,
    /// <summary>
    /// 大跳
    /// </summary>
    LongJump,
}

/// <summary>
/// 能力类
/// </summary>
public class Ability : MonoBehaviour
{
    public AbilityTip tip;
}
