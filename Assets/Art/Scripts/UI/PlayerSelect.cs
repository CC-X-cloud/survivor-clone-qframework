using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace WebProject
{
	public class PlayerSelectData : UIPanelData
	{
	}
	public partial class PlayerSelect : UIPanel
	{
		protected override void OnInit(IUIData uiData = null)
		{
			mData = uiData as PlayerSelectData ?? new PlayerSelectData();
			// please add init code here
		}
		
		protected override void OnOpen(IUIData uiData = null)
		{
		}
		
		protected override void OnShow()
		{
		}
		
		protected override void OnHide()
		{
		}
		
		protected override void OnClose()
		{
		}
	}
}
