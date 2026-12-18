using QFramework;
using System;
using System.Collections.Generic;

namespace WebProject
{
    public class EquipmentSystem : AbstractSystem
    {
        
        public Dictionary<string, WeaponBase> playerOwned = new Dictionary<string, WeaponBase>();

        public List<WeaponBase> weaponAvailable = new List<WeaponBase>();

        private ResLoader mResLoder = ResLoader.Allocate();

        PlayerModel mPlayerModel;
        WeaponConfigSO weaponConfigSO;
        protected override void OnInit()
        {
            mPlayerModel = this.GetModel<PlayerModel>();
            InitWeaponData();
        }

        void InitWeaponData()
        {
            weaponConfigSO = mResLoder.LoadSync<WeaponConfigSO>("WeaponConfigSO");
            foreach (var weapon in weaponConfigSO.weaponAvailable)
            {
                //这里应该要加入攻击策略的初始化，同时把攻击策略加入到武器数据中
                //用反射来获取攻击策略的类型，然后实例化攻击策略，并把攻击策略加入到武器数据中

                //上面的方法现阶段不需要这么复杂，直接写一个工厂类来创建攻击策略，然后把攻击策略加入到武器数据中
                //IAttackStrategy attackStrategy = mAttackStrategyFactory.CreateAttackStrategy(weapon.attackType);

                //现在采用SO和接口混合模式。
                weaponAvailable.Add(new WeaponBase(weapon));
            }
        }
        public void RandomGetWeaponData(out WeaponBase weaponBase)
        {
            //后面加入判断武器升级，以及等级情况。
            weaponBase = null;
            int randomIndex = UnityEngine.Random.Range(0, weaponAvailable.Count);
            weaponBase = weaponAvailable[randomIndex];
        }
        public void AddWeaponData(WeaponBase weaponBase)
        {
            if (!playerOwned.ContainsKey(weaponBase.weaponID))
            {
                playerOwned.Add(weaponBase.weaponID, weaponBase);
            }
            else
            {
                //玩家已经拥有了这个武器，升级武器等级
                //如果武器等级已经达到最大等级，则不再升级，同时从可获得武器列表中移除该武器
                WeaponBase cur = playerOwned[weaponBase.weaponID];
                if (cur.IsLevelMax())
                {
                    weaponAvailable.Remove(cur);
                }
                cur.LevelUp();
            }
        }
        public void InitPlayerWeapon(WeaponSO mSO)
        {
            playerOwned[mSO.weaponID] = new WeaponBase(mSO);
        }
    }
}
