using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace WebProject
{
	// Generate Id:847b11d7-da17-436b-b01e-414544af8406
	public partial class PlayerSelect
	{
		public const string Name = "PlayerSelect";
		
		
		private PlayerSelectData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			
			mData = null;
		}
		
		public PlayerSelectData Data
		{
			get
			{
				return mData;
			}
		}
		
		PlayerSelectData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new PlayerSelectData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
