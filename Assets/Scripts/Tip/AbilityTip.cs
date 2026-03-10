using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName ="AbilityTip")]
public class AbilityTip : ScriptableObject
{
    public string abilityName = "Ability";
    public AbilityTypes type;
    public string strTip;
    public string strReturnTip = "按 / 键返回";
    public string strInputTip = " ↓ 键 互动";
    public InputService inputService;
}
