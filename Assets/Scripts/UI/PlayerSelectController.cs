using UnityEngine;
using QFramework;

// 1.请在菜单 编辑器扩展/Namespace Settings 里设置命名空间
// 2.命名空间更改后，生成代码之后，需要把逻辑代码文件（非 Designer）的命名空间手动更改
namespace WebProject
{
	public partial class PlayerSelectController : ViewController
	{
		public GameObject PlayerSinglePrefab;
		public Transform PlayerSingleParent;

        private ResLoader mResLoder;
        private PlayerConfigSO playerConfig;

        void Start()
		{
			mResLoder = ResLoader.Allocate();
            BackBtn.onClick.AddListener(() =>
			{
				UIKit.ClosePanel<PlayerSelect>();
			});
			playerConfig = mResLoder.LoadSync<PlayerConfigSO>("PlayerConfigSO");
			foreach (var player in playerConfig.playerConfigs)
			{
				GameObject.Instantiate(PlayerSinglePrefab, PlayerSingleParent).GetComponent<PlayerSingle>().Init(player);
            }
        }
		


	}
}
