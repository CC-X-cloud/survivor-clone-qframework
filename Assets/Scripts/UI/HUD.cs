using UnityEngine;
using QFramework;
using UnityEngine.UI;

// 1.请在菜单 编辑器扩展/Namespace Settings 里设置命名空间
// 2.命名空间更改后，生成代码之后，需要把逻辑代码文件（非 Designer）的命名空间手动更改
namespace WebProject
{
	public partial class HUD : ViewController
	{
		[Header("经验条")]
		public Slider exBar;
		[Header("升级奖励面板")]
		public GameObject rewardPanel;

		private PlayerModel playerModel;
		void Start()
		{
			playerModel = this.GetModel<PlayerModel>();

			this.RegisterEvent<ExperienceChange>(e =>
			{
				UpdateExperience();
				
			}).UnRegisterWhenGameObjectDestroyed(this);
			this.RegisterEvent<LevelChange>(e =>
			{
				UpdateLevel();
            });
		}
		void UpdateExperience() {
			exBar.value = playerModel.experience;
		}
		void UpdateLevel()
		{
			exBar.value = playerModel.experience;
			exBar.maxValue = playerModel.nxtlevelnedd;
		}
	}
}
