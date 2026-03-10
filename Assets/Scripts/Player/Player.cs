using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 玩家
/// </summary>
public class Player : MonoBehaviour
{
    // 玩家公共初始数据
    public PlayerMovementData data;
    // 刚体
    private Rigidbody2D rb;
    public Rigidbody2D Rb => rb;

    // 玩家碰撞器
    private Collider2D col;
    public Collider2D Col => col;
    // 能力解锁触发器
    private Collider2D colAbility;
    public Collider2D ColAbility => colAbility;

    // 精灵渲染器
    private SpriteRenderer spriteRenderer;
    public SpriteRenderer SpriteRenderer => spriteRenderer;
    // 玩家输入
    public PlayerInput playerInput;
    // 玩家状态机
    public PlayerStateMachine stateMachine;
    // 玩家碰撞检测
    public PlayerCollision playerCollision;
    // 玩家状态切换条件
    public PlayerCondition playerCondition;
    // 玩家物理移动
    public PlayerMovement playerMovement;
    // 玩家能力
    public PlayerAbility playerAbility;
    // 输入设备判断
    public InputDeviceDetector inputDeviceDetector;
    // 能力预设体
    public GameObject prefabAbility;

    public List<AbilityTip> abilityTips;

    public List<Vector3> posList;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerInput.player = this;
        stateMachine = new PlayerStateMachine(this);
        playerCollision.player = this;
        playerCondition = new PlayerCondition(this);
        playerMovement.player = this;
        playerAbility = new PlayerAbility(this, data, prefabAbility, abilityTips, posList);
    }
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        stateMachine.LogicUpdate();
        // 朝向改变
        if (playerInput.MoveInput > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (playerInput.MoveInput < 0)
        {
            spriteRenderer.flipX = true;
        }
    }

    private void FixedUpdate()
    {
        stateMachine.PhysicsUpdate();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ability"))
        {
            colAbility = collision;
            // 显示按键提示面板
            TipInputPanel.Instance.Show();
            // 按键提示更新
            TipInputPanel.Instance.txtTipInputUI.SetTxtTip(colAbility.GetComponent<Ability>().tip.strInputTip);
        }
        if (collision.gameObject.layer == LayerMask.NameToLayer("Pass"))
        {
            OverPanel.Instance.Show();
            playerInput.DisableInput();
        }
    }


    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ability"))
        {
            // 隐藏按键提示面板
            TipInputPanel.Instance.Hide();
            colAbility = null;
        }
    }

}
