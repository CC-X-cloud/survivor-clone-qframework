using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AttackStrategyBase : ScriptableObject, IAttackStrategy
{
    [Header("基础配置")]
    public string attackStrategyName;

    public abstract void Execute(Transform player,float damage);
}
