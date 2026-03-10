using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
/// <summary>
/// 输入设备判断
/// </summary>
public class InputDeviceDetector : MonoBehaviour
{
    public bool usingGamepad;
    public bool changeInput;

    private void OnEnable()
    {
        InputSystem.onEvent += OnInputEvent;
    }

    private void OnDisable()
    {
        InputSystem.onEvent -= OnInputEvent;
    }

    private void OnInputEvent(InputEventPtr eventPtr, InputDevice device)
    {
        if (!eventPtr.IsA<StateEvent>() && !eventPtr.IsA<DeltaStateEvent>())
            return;

        bool isGamepad = device is Gamepad;

        if (usingGamepad != isGamepad)
        {
            usingGamepad = isGamepad;
            changeInput = true;
        }
        else
        {
            changeInput = false;
        }
    }
}