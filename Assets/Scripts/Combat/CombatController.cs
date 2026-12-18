using QFramework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WebProject {
    public partial class CombatController : ViewController
    {
        EquipmentSystem mEquipmentSystem;

        public void Start()
        {
            mEquipmentSystem = this.GetSystem<EquipmentSystem>();
        }
        public void Update()
        {
            Attack();
        }
        public void Attack()
        {
            // 获取当前武器的攻击策略
            foreach (var weapon in mEquipmentSystem.playerOwned)
            {
                WeaponBase cur = weapon.Value;
                cur.DoAttack(this.transform, Time.fixedTime);
            }
        }
    }
    
}
