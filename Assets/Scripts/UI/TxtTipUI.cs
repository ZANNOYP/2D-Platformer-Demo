using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
/// <summary>
/// 提示文本UI
/// </summary>
public class TxtTipUI : MonoBehaviour
{
    public TextMeshProUGUI txtTip;
    /// <summary>
    /// 设置文本提示
    /// </summary>
    /// <param name="strTip"></param>
    public void SetTxtTip(string strTip)
    {
        txtTip.text = strTip;
    }
}
