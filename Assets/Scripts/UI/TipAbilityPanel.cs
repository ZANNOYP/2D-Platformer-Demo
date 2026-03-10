using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TipAbilityPanel : MonoBehaviour
{
    private static TipAbilityPanel instance;
    public static TipAbilityPanel Instance => instance;
    private TipAbilityPanel() { }

    public TxtTipUI txtTipUI;
    public TxtTipUI txtReturnTipUI;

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
