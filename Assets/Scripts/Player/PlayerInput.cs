using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
/// <summary>
/// 玩家输入类
/// </summary>
public class PlayerInput : MonoBehaviour
{
    // 玩家
    public Player player;
    // 左右输入
    private float moveInput;
    public float MoveInput => moveInput;
    // 跳跃缓存
    public bool jumpPressed;
    public bool JumpPressed => jumpPressed;
    // 跳跃按下缓存定时器
    private float jumpPressedBufferTimer;
    public float JumpPressedBufferTimer => jumpPressedBufferTimer;
    // 短跳输入
    public bool jumpReleased;
    public bool JumpReleased => jumpReleased;
    // 冲刺输入
    private bool dashInput;
    public bool DashInput => dashInput;
    // 下跳输入
    private bool dropJumpInput;
    public bool DropJumpInput => dropJumpInput;

    // 跳跃土狼定时器
    private float coyoteTimer;
    public float CoyoteTimer => coyoteTimer;
    // 土狼时间缓存
    private bool isCoyote;
    public bool IsCoyote => isCoyote;
    // 能力获取输入
    private bool getAbilityInput;
    public bool GetAbilityInput => getAbilityInput;
    // 关闭提示面板输入
    private bool closeTipInput;
    public bool CloseTipInput => closeTipInput;

    private PlayerInputActions playerInputActions; 

    private void Awake()
    {
        playerInputActions = new PlayerInputActions();
        playerInputActions.Player.Jump.performed += OnJump;
        playerInputActions.Player.Jump.canceled += OnSmallJump;
        playerInputActions.Player.DropJump.performed += OnDropJump;
        playerInputActions.Player.Dash.performed += OnDash;
        playerInputActions.Player.GetAbility.performed += OnGetAbility;
        playerInputActions.Player.CloseTip.performed += OnCloseTip;
    }
    /// <summary>
    /// 激活输入
    /// </summary>
    public void EnableInput()
    {
        playerInputActions.Enable();
    }
    /// <summary>
    /// 失活输入
    /// </summary>
    public void DisableInput()
    {
        playerInputActions.Disable();
    }

    private void OnDestroy()
    {
        playerInputActions.Player.Jump.performed -= OnJump;
        playerInputActions.Player.Jump.canceled -= OnSmallJump;
        playerInputActions.Player.DropJump.performed -= OnDropJump;
        playerInputActions.Player.Dash.performed -= OnDash;
        playerInputActions.Player.GetAbility.performed -= OnGetAbility;
        playerInputActions.Player.CloseTip.performed -= OnCloseTip;
    }

    private void Update()
    {
        // 移动输入
        moveInput = playerInputActions.Player.Move.ReadValue<Vector2>().x;

        JumpPressedTimer();
        CoyoteTime();
    }
    /// <summary>
    /// 注册跳跃按下事件
    /// </summary>
    private void OnJump(InputAction.CallbackContext ctx)
    {
        jumpPressedBufferTimer = player.playerAbility.Runtime.jumpPressedBufferTime;
        jumpPressed = true;
    }

    /// <summary>
    /// 跳跃缓存计时递减
    /// </summary>
    private void JumpPressedTimer()
    {
        // 每帧减少缓存计时
        if (jumpPressedBufferTimer > 0)
        {
            jumpPressedBufferTimer -= Time.deltaTime;
        }
        else
        {
            jumpPressed = false;
        }
    }

    /// <summary>
    /// 注册跳跃松开事件
    /// </summary>
    private void OnSmallJump(InputAction.CallbackContext ctx)
    {
        jumpReleased = true;
    }
    /// <summary>
    /// 注册下跳按下事件
    /// </summary>
    private void OnDropJump(InputAction.CallbackContext ctx)
    {
        dropJumpInput = true;
    }
    /// <summary>
    /// 注册冲刺事件
    /// </summary>
    private void OnDash(InputAction.CallbackContext ctx)
    {
        dashInput = true;
    }
    /// <summary>
    /// 注册获取能力事件
    /// </summary>
    private void OnGetAbility(InputAction.CallbackContext ctx)
    {
        getAbilityInput = true;
    }
    /// <summary>
    /// 注册关闭提示事件
    /// </summary>
    private void OnCloseTip(InputAction.CallbackContext ctx)
    {
        closeTipInput = true;
    }

    /// <summary>
    /// 土狼计时
    /// </summary>
    private void CoyoteTime()
    {
        if (!player.playerCollision.IsGrounded && !player.playerCollision.Platformed)
        {
            if (coyoteTimer > 0)
            {
                // 每帧减少土狼时间
                coyoteTimer -= Time.deltaTime;
            }
            else
            {
                isCoyote = false;
            }
        }
    }

    /// <summary>
    /// 重置跳跃按下缓存定时器
    /// </summary>
    public void ResetJumpPressedBufferTimer()
    {
        jumpPressedBufferTimer = 0f;
        jumpPressed = false;
    }

    /// <summary>
    /// 重置土狼定时器
    /// </summary>
    public void ResetCoyoteTimer()
    {
        // 重置土狼时间
        coyoteTimer = player.playerAbility.Runtime.coyoteTime;
        isCoyote = true;
    }
    /// <summary>
    /// 重置跳跃松开
    /// </summary>
    public void ResetJumpReleased()
    {
        jumpReleased = false;
    }
    /// <summary>
    /// 重置下跳输入
    /// </summary>
    public void ResetDropJumpInput()
    {
        dropJumpInput = false;
    }
    /// <summary>
    /// 重置冲刺输入
    /// </summary>
    public void ResetDashInput()
    {
        dashInput = false;
    }
    /// <summary>
    /// 重置能力获取输入
    /// </summary>
    public void ResetGetAbilityInput()
    {
        getAbilityInput = false;
    }

    /// <summary>
    /// 重置关闭提示输入
    /// </summary>
    public void ResetCloseTipInput()
    {
        closeTipInput = false;
    }
}
