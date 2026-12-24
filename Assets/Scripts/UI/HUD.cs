using QFramework;
using UnityEngine;
using UnityEngine.UI;

namespace WebProject
{
    public partial class HUD : ViewController
    {
        [Header("经验条")]
        public Slider exBar;
        [Header("升级奖励面板")]
        public GameObject rewardPanel;

        PlayerModel playerModel;

        void Start()
        {
            playerModel = this.GetModel<PlayerModel>();
            UpdateExperienceBar();

            // CORE-LOOP: both subscriptions must be removed on a scene change/restart.
            this.RegisterEvent<ExperienceChange>(_ => UpdateExperienceBar())
                .UnRegisterWhenGameObjectDestroyed(this);
            this.RegisterEvent<LevelChange>(_ => UpdateExperienceBar())
                .UnRegisterWhenGameObjectDestroyed(this);
        }

        void UpdateExperienceBar()
        {
            exBar.maxValue = playerModel.nxtlevelnedd;
            exBar.value = playerModel.experience;
        }
    }
}
