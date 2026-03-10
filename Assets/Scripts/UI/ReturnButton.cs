using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// 返回按钮
/// </summary>
public class ReturnButton : MonoBehaviour
{
    public Button returnButton;
    public Player player;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnClick()
    {
        // 隐藏结束界面
        OverPanel.Instance.Hide();
        // 打开开始界面
        BeginPanel.Instance.Show();
        // 失活输入
        player.playerInput.DisableInput();
        // 玩家位置重置
        player.playerMovement.ResetPos();
        // 玩家能力重置
        player.playerAbility.ResetAbility();
        // 能力位置重生
        player.playerAbility.GenerateAbility();
    }
}
