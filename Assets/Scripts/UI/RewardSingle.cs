using System;
using QFramework;
using UnityEngine.UI;

namespace WebProject
{
    public partial class RewardSingle : ViewController
    {
        public Image weaponImage;
        public Button select;

        public void Init(WeaponSO weapon, Action<WeaponSO> onSelected)
        {
            // CORE-LOOP: the run controller, not the reward button, decides when to resume.
            weaponImage.sprite = weapon.icon;
            select.onClick.AddListener(() => onSelected(weapon));
        }
    }
}
