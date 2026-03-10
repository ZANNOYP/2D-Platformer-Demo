using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 结束界面
/// </summary>
public class OverPanel : MonoBehaviour
{
    private static OverPanel instance;
    public static OverPanel Instance => instance;
    private OverPanel() { }

    private void Awake()
    {
        instance = this;
        Hide();
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /// <summary>
    /// 显示面板
    /// </summary>
    public void Show()
    {
        gameObject.SetActive(true);
    }
    /// <summary>
    /// 隐藏面板
    /// </summary>
    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
