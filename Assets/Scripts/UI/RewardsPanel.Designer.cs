using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace WebProject
{
	// Generate Id:4bbd4571-89d6-4d84-8516-4fd4fa68c6e4
	public partial class RewardsPanel
	{
		public const string Name = "RewardsPanel";
		
		
		private RewardsPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			
			mData = null;
		}
		
		public RewardsPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		RewardsPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new RewardsPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
