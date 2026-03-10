using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnlockVerticalState : PlayerVerticalState
{
    public UnlockVerticalState(Player player) : base(player)
    {

    }

    public override void Enter()
    {
        player.playerMovement.StopMove();
        player.playerCondition.SetIsUnlock(true);
        player.playerAbility.UnlockAbility(player.ColAbility.GetComponent<Ability>().tip.type);
        // 打开能力使用提示面板
        TipAbilityPanel.Instance.Show();
        string strTip = ReplaceStr();
        TipAbilityPanel.Instance.txtTipUI.SetTxtTip(strTip);
        string strReturn = ReplaceReturnStr();
        TipAbilityPanel.Instance.txtReturnTipUI.SetTxtTip(strReturn);
    }

    public override void LogicUpdate()
    {
        // 关闭面板退出状态
        if (player.playerInput.CloseTipInput) 
        {
            player.playerInput.ResetCloseTipInput();
            player.stateMachine.ChangeVerticalState(VerticalState.Idle);
            player.stateMachine.ChangeHorizontalState(HorizontalState.Idle);
        }

        if (player.inputDeviceDetector.changeInput)
        {
            string strTip = ReplaceStr();
            TipAbilityPanel.Instance.txtTipUI.SetTxtTip(strTip);
            string strReturn = ReplaceReturnStr();
            TipAbilityPanel.Instance.txtReturnTipUI.SetTxtTip(strReturn);
        }
    }

    public override void Exit()
    {
        TipAbilityPanel.Instance.Hide();
        player.playerCondition.SetIsUnlock(false);
        TipInputPanel.Instance.Hide();
        GameObject.Destroy(player.ColAbility.gameObject);
    }
    /// <summary>
    /// 替换按键提示文本
    /// </summary>
    /// <returns></returns>
    private string ReplaceStr()
    {
        if (player.ColAbility == null || player.ColAbility.GetComponent<Ability>() == null || player.inputDeviceDetector == null)
            return "";
        string str = player.ColAbility.GetComponent<Ability>().tip.strTip;
        string replaceStr = null;
        if (player.inputDeviceDetector.usingGamepad)
        {
            switch (player.ColAbility.GetComponent<Ability>().tip.type)
            {
                case AbilityTypes.DoubleJump:
                case AbilityTypes.WallJump:
                    replaceStr = player.ColAbility.GetComponent<Ability>().tip.inputService.gamepadJump;
                    break;
                case AbilityTypes.Dash:
                    replaceStr = player.ColAbility.GetComponent<Ability>().tip.inputService.gamepadDash;
                    break;
            }
        }
        else
        {
            switch (player.ColAbility.GetComponent<Ability>().tip.type)
            {
                case AbilityTypes.DoubleJump:
                case AbilityTypes.WallJump:
                    replaceStr = player.ColAbility.GetComponent<Ability>().tip.inputService.keyboardJump;
                    break;
                case AbilityTypes.Dash:
                    replaceStr = player.ColAbility.GetComponent<Ability>().tip.inputService.keyboardDash;
                    break;
            }
        }
        
        str = str.Replace("/", replaceStr);
        return str;
    }
    /// <summary>
    /// 替换返回按键提示文本
    /// </summary>
    /// <returns></returns>
    private string ReplaceReturnStr()
    {
        if (player.ColAbility == null || player.ColAbility.GetComponent<Ability>() == null || player.inputDeviceDetector == null)
            return "";
        string str = player.ColAbility.GetComponent<Ability>().tip.strReturnTip;
        string replaceStr = null;
        if (player.inputDeviceDetector.usingGamepad)
        {
            replaceStr = player.ColAbility.GetComponent<Ability>().tip.inputService.gamepadReturn;
        }
        else
        {
            replaceStr = player.ColAbility.GetComponent<Ability>().tip.inputService.keyboardReturn;
        }
        str = str.Replace("/", replaceStr);
        return str;
    }
}
