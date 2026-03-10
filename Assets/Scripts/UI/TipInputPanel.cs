using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 输入提示面板
/// </summary>
public class TipInputPanel : MonoBehaviour
{
    private static TipInputPanel instance;
    public static TipInputPanel Instance => instance;
    private TipInputPanel(){ }
    // 提示界面显示
    private bool isShow;
    public bool IsShow => isShow;

    public TxtTipUI txtTipInputUI;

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
        isShow = true;
    }
    /// <summary>
    /// 隐藏面板
    /// </summary>
    public void Hide()
    {
        gameObject.SetActive(false);
        isShow = false;
    }
}
