using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace WebProject
{
	// Generate Id:49acc4a6-bf64-4c10-b8fd-ff7250e3b923
	public partial class DaethPanel
	{
		public const string Name = "DaethPanel";
		
		
		private DaethPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			
			mData = null;
		}
		
		public DaethPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		DaethPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new DaethPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
