using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WeaponConfigSO", menuName = "Game Data/Equipment/Weapon/Weapon Config", order = 1)]
public class WeaponConfigSO : ScriptableObject
{
    [Header("可在游戏中的武器")]
    public List<WeaponSO> weaponAvailable = new List<WeaponSO>();
    [Header("默认武器")]
    public List<WeaponSO> weaponDefault = new List<WeaponSO>();
}
