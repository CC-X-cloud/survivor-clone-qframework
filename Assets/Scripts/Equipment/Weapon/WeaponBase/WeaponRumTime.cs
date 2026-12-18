using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponRumTime
{
    public int level;
    public float attackHarm;
    public float lastAttackTime;
    public float attackInterval;
    public WeaponRumTime(WeaponSO config)
    {
       this.level = config.level;
       this.attackHarm = config.attackHarm;
       this.attackInterval = config.attackInterval;
       this.lastAttackTime = 0f;
    }

    public void LevelUp()
    {
        level++;
        attackHarm *= 1.5f;
        if (attackInterval > 0.5)
        {
            attackInterval *= 0.9f;
        }
    }
}
