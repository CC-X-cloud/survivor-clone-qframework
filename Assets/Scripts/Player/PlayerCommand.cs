using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using QFramework;

namespace WebProject
{
    public class PlayerCommand
    {

    }
    public class PlayerModelInitCommand : AbstractCommand
    {
        PlayerSO mInitSO;
        PlayerModel mModel;
        
        public PlayerModelInitCommand(PlayerSO initSO)
        {
            mInitSO = initSO;
        }
        protected override void OnExecute()
        {
            mModel = this.GetModel<PlayerModel>();
            mModel.health = mInitSO.health;
            mModel.speed = mInitSO.speed;
            this.GetSystem<EquipmentSystem>().InitPlayerWeapon(mInitSO.startingWeapon);
        }
    }

}

