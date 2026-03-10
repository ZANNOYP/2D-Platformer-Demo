using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DashVerticalState : PlayerVerticalState
{
    public DashVerticalState(Player player) : base(player)
    {

    }

    public override void LogicUpdate()
    {
        if (!player.playerCondition.IsDash)
        {
            player.stateMachine.ChangeVerticalState(VerticalState.Idle);
        }
    }
}
