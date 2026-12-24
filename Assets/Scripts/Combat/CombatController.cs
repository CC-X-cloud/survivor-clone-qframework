using QFramework;
using UnityEngine;

namespace WebProject
{
    public partial class CombatController : ViewController
    {
        EquipmentSystem equipmentSystem;

        void Start()
        {
            equipmentSystem = this.GetSystem<EquipmentSystem>();
        }

        void Update() => Attack();

        public void Attack()
        {
            // CORE-LOOP: Update still runs at timeScale 0; combat must explicitly stop.
            if (Time.timeScale <= 0f) return;
            foreach (var weapon in equipmentSystem.EquippedWeapons)
                weapon.DoAttack(transform, Time.time);
        }
    }
}
