using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// 开始按钮
/// </summary>
public class StartButton : MonoBehaviour
{
    public Button startButton;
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
        BeginPanel.Instance.Hide();
        player.playerInput.EnableInput();
    }
}
