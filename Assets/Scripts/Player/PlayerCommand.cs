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
        
        public PlayerModelInitCommand(PlayerSO initSO)
        {
            mInitSO = initSO;
        }
        protected override void OnExecute()
        {
            this.GetModel<PlayerModel>().ResetRun(mInitSO);
            this.GetSystem<EquipmentSystem>().InitPlayerWeapon(mInitSO.startingWeapon);
        }
    }

}
