using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponBase
{
    public string weaponID;
    public Sprite icon;
    public int maxLevel;
    private IAttackStrategy attackStrategy;
    private WeaponRumTime weaponData;
    
    public WeaponBase(WeaponSO config)
    {
        //这里还要加入攻击策略的初始化,补：这个在装备系统里完成了。
        weaponID = config.weaponID;
        icon = config.icon;
        maxLevel = config.maxLevel;
        attackStrategy = config.attackStrategy;
        weaponData = new WeaponRumTime(config);
    }
    public void DoAttack(Transform player,float timeNow)
    {
        weaponData.lastAttackTime = timeNow;
        if(IsCollDown(timeNow)) return;
        attackStrategy?.Execute(player);
    }
    public void LevelUp()
    {
        weaponData.LevelUp();
    }
    public bool IsLevelMax()
    {
        if(maxLevel == weaponData.level) return true;
        return false;
    }
    public bool IsCollDown(float curTime)
    {
        float interval = curTime - weaponData.lastAttackTime;
        if(interval >= weaponData.lastAttackTime) return true;
        return false;
    }
}
