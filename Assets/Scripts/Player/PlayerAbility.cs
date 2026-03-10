using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
/// <summary>
/// 玩家能力类
/// </summary>
public class PlayerAbility
{
    // 玩家
    private Player player;
    // 玩家运行时数据
    private PlayerRuntimeData runtime = new PlayerRuntimeData();
    public PlayerRuntimeData Runtime => runtime;
    // 解锁冲刺
    private bool unlockDash;
    public bool UnlockDash => unlockDash;
    // 解锁墙跳
    private bool unlockWallJump;
    public bool UnlockWallJump => unlockWallJump;
    // 能力预设体
    private GameObject prefabAbility;

    private List<AbilityTip> abilityTips = new List<AbilityTip>();

    private List<Vector3> posList = new List<Vector3>();

    public PlayerAbility(Player player, PlayerMovementData data, GameObject prefabAbility, List<AbilityTip> abilityTips, List<Vector3> posList)
    {
        this.player = player;
        InitData(data);
        this.prefabAbility = prefabAbility;
        this.abilityTips = abilityTips;
        this.posList = posList;
        GenerateAbility();
    }

    /// <summary>
    /// 初始化玩家初始数据
    /// </summary>
    private void InitData(PlayerMovementData data)
    {
        runtime.moveSpeed = data.moveSpeed;
        runtime.acceleration = data.acceleration;
        runtime.deceleration = data.deceleration;
        runtime.airAcceleration = data.airAcceleration;
        runtime.airDeceleration = data.airDeceleration;
        runtime.dashSpeed = data.dashSpeed;
        runtime.dashTime = data.dashTime;
        runtime.jumpSpeed = data.jumpSpeed;
        runtime.minJumpSpeed = data.minJumpSpeed;
        runtime.gravity = data.gravity;
        runtime.jumpPressedBufferTime = data.jumpPressedBufferTime;
        runtime.jumpReleasedBufferTime = data.jumpReleasedBufferTime;
        runtime.coyoteTime = data.coyoteTime;
        runtime.maxJumpCount = data.maxJumpCount;
        runtime.wallJumpVelocityX = data.wallJumpVelocityX;
        runtime.wallJumpVelocityY = data.wallJumpVelocityY;
    }

    /// <summary>
    /// 增加最大跳跃次数
    /// </summary>
    public void AddJumpCount()
    {
        runtime.maxJumpCount++;
    }
    /// <summary>
    /// 解锁墙跳
    /// </summary>
    public void UnLockWallJump(bool unlockWallJump)
    {
        this.unlockWallJump = unlockWallJump;
    }
    /// <summary>
    /// 解锁冲刺
    /// </summary>
    public void UnLockDash(bool unlockDash)
    {
        this.unlockDash = unlockDash;
    }

    /// <summary>
    /// 解锁能力
    /// </summary>
    /// <param name="type"></param>
    public void UnlockAbility(AbilityTypes type)
    {
        switch(type)
        {
            case AbilityTypes.DoubleJump:
                AddJumpCount();
                break;
            case AbilityTypes.Dash:
                UnLockDash(true);
                break;
            case AbilityTypes.WallJump:
                UnLockWallJump(true);
                break;
        }
    }
    /// <summary>
    /// 重置能力
    /// </summary>
    public void ResetAbility()
    {
        runtime.maxJumpCount = 1;
        UnLockDash(false);
        UnLockWallJump(false);
    }

    /// <summary>
    /// 生成能力预设体
    /// </summary>
    public void GenerateAbility()
    {
        GameObject obj;
        for (int i = 0; i < abilityTips.Count; i++) 
        {
            obj = GameObject.Instantiate(prefabAbility);
            obj.name = abilityTips[i].abilityName;
            obj.transform.position = posList[i];
            obj.GetComponent<Ability>().tip = abilityTips[i];
        }
    }

}
