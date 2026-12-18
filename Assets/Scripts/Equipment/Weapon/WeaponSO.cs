using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewWeapon",
    menuName = "Game Data/Equipment/Weapon/Weapon",
    order = 1
    )]
public class WeaponSO : ScriptableObject
{
    [Header("武器唯一ID")]
    public string weaponID;
    [Header("武器数据")]
    public float attackInterval;
    public float attackHarm;
    public int level;
    public int maxLevel;
    [Header("武器选择图像")]
    public Sprite icon;
    [Header("武器攻击类型")]
    //public EweaponAttackTypes attackType = EweaponAttackTypes.None;
    [SerializeField]
    private AttackStrategyBase AttackStrategy;

    // 对外暴露只读属性，保证封装性
    public IAttackStrategy attackStrategy => AttackStrategy;
}

