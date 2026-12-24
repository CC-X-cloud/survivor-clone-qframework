using System.Collections.Generic;
using QFramework;
using UnityEngine;

namespace WebProject
{
    public class EquipmentSystem : AbstractSystem
    {
        readonly Dictionary<string, WeaponBase> playerOwned = new Dictionary<string, WeaponBase>();
        readonly List<WeaponSO> weaponCatalog = new List<WeaponSO>();
        readonly ResLoader resLoader = ResLoader.Allocate();

        public IEnumerable<WeaponBase> EquippedWeapons => playerOwned.Values;

        protected override void OnInit()
        {
            var config = resLoader.LoadSync<WeaponConfigSO>("WeaponConfigSO");
            var weaponIds = new HashSet<string>();
            foreach (var weapon in config.weaponAvailable)
            {
                if (weapon != null && !string.IsNullOrEmpty(weapon.weaponID) && weaponIds.Add(weapon.weaponID))
                    weaponCatalog.Add(weapon);
            }
        }

        public List<WeaponSO> DrawWeaponRewards(int count)
        {
            // CORE-LOOP: draw from a fresh list without replacement; exclude maxed weapons.
            var candidates = new List<WeaponSO>();
            foreach (var weapon in weaponCatalog)
            {
                if (!playerOwned.TryGetValue(weapon.weaponID, out WeaponBase owned) || !owned.IsLevelMax())
                    candidates.Add(weapon);
            }

            int drawCount = Mathf.Clamp(count, 0, candidates.Count);
            var results = new List<WeaponSO>(drawCount);
            for (int i = 0; i < drawCount; i++)
            {
                int index = Random.Range(0, candidates.Count);
                results.Add(candidates[index]);
                candidates.RemoveAt(index);
            }
            return results;
        }

        public void AddWeaponData(WeaponSO config)
        {
            if (playerOwned.TryGetValue(config.weaponID, out WeaponBase owned))
                owned.LevelUp();
            else
                playerOwned.Add(config.weaponID, new WeaponBase(config));
        }

        public void InitPlayerWeapon(WeaponSO config)
        {
            // CORE-LOOP: configuration is shared, but equipped runtime state belongs to one run.
            playerOwned.Clear();
            if (config != null) AddWeaponData(config);
        }
    }
}
