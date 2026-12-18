using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace WebProject
{
	public class RewardsPanelData : UIPanelData
	{
	}
	public partial class RewardsPanel : UIPanel
	{
		protected override void OnInit(IUIData uiData = null)
		{
			mData = uiData as RewardsPanelData ?? new RewardsPanelData();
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
