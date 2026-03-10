using UnityEngine;
using UnityEngine.InputSystem;
/// <summary>
/// 输入设备判断
/// </summary>
public class InputDeviceDetector : MonoBehaviour
{
    // 使用控制器
    public bool usingGamepad;
    public bool changeInput;

    private void OnEnable()
    {
        InputSystem.onActionChange += OnActionChange;
    }

    private void OnDisable()
    {
        InputSystem.onActionChange -= OnActionChange;
    }

    private void OnActionChange(object obj, InputActionChange change)
    {
        if (change != InputActionChange.ActionPerformed) return;

        var action = obj as InputAction;
        if (action == null) return;

        bool isGamepad = action.activeControl.device is Gamepad;

        // 只在设备状态变化时触发
        if (usingGamepad != isGamepad)
        {
            changeInput = true;
            usingGamepad = isGamepad;
        }
        else
        {
            changeInput = false;
        }
    }
}