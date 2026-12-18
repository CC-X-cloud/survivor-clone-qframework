using QFramework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace WebProject
{
    public partial class RewardSingle : ViewController
    {
        public Image weaponImage;
        public Button select;


        public void Init(WeaponBase weaponSO, EquipmentSystem mEquipmentSystem)
        {
            
            weaponImage.sprite = weaponSO.icon;
            select.onClick.AddListener(() =>
            {
                Debug.Log("选择了武器" + weaponSO.weaponID);
                //这里要把武器数据加入到玩家的武器数据中
                mEquipmentSystem.AddWeaponData(weaponSO);
                UIKit.ClosePanel<RewardsPanel>();
                Time.timeScale = 1;
            });
        }
    }
}

