// Generate Id:a87c4c6c-e887-4b1c-ba42-b1bd7123fd70
using UnityEngine;

// 1.请在菜单 编辑器扩展/Namespace Settings 里设置命名空间
// 2.命名空间更改后，生成代码之后，需要把逻辑代码文件（非 Designer）的命名空间手动更改
namespace WebProject
{
	public partial class PlayerSingle : QFramework.IController
	{
		public UnityEngine.UI.Button SelectBtn;
		
		public UnityEngine.UI.Image PlayerImage;
		
		QFramework.IArchitecture QFramework.IBelongToArchitecture.GetArchitecture()=>WebProject.WebGL.Interface;
	}
}
