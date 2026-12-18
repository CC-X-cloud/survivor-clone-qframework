// Generate Id:eefa2201-ae26-4793-a650-ef70d55f47f2
using UnityEngine;

// 1.请在菜单 编辑器扩展/Namespace Settings 里设置命名空间
// 2.命名空间更改后，生成代码之后，需要把逻辑代码文件（非 Designer）的命名空间手动更改
namespace WebProject
{
	public partial class PlayerSelectController : QFramework.IController
	{
		public UnityEngine.UI.Button BackBtn;
		
		public UnityEngine.GameObject PlayerContent;
		
		QFramework.IArchitecture QFramework.IBelongToArchitecture.GetArchitecture()=>WebProject.WebGL.Interface;
	}
}
