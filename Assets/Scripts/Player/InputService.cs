using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "InputService")]
public class InputService : ScriptableObject
{
    [Header("键盘按键提示")]
    public string keyboardJump = "Space";
    public string keyboardDropJump = "⬇+Space";
    public string keyboardDash = "Left Ctrl";
    public string keyboardReturn = "C";

    [Header("控制器按键提示")]
    public string gamepadJump = "A";
    public string gamepadDropJump = "⬇+A";
    public string gamepadDash = "RT";
    public string gamepadReturn = "B";
}
