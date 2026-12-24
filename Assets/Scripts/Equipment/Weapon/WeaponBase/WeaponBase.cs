using UnityEngine;

public class WeaponBase
{
    readonly IAttackStrategy attackStrategy;
    readonly WeaponRumTime weaponData;
    readonly int maxLevel;

    public WeaponBase(WeaponSO config)
    {
        maxLevel = Mathf.Max(config.level, config.maxLevel);
        attackStrategy = config.attackStrategy;
        weaponData = new WeaponRumTime(config);
    }

    public void DoAttack(Transform player, float timeNow)
    {
        // CORE-LOOP: read the configured interval and update the timestamp only when firing.
        float interval = Mathf.Max(0.01f, weaponData.attackInterval);
        if (attackStrategy == null || timeNow - weaponData.lastAttackTime < interval) return;

        weaponData.lastAttackTime = timeNow;
        attackStrategy.Execute(player, weaponData.attackHarm);
    }

    public void LevelUp()
    {
        if (!IsLevelMax()) weaponData.LevelUp();
    }

    public bool IsLevelMax() => weaponData.level >= maxLevel;
}
