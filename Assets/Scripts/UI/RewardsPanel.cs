using System;
using System.Collections.Generic;
using QFramework;

namespace WebProject
{
    public class RewardsPanelData : UIPanelData
    {
        public IReadOnlyList<WeaponSO> Choices { get; }
        public Action<WeaponSO> OnSelected { get; }

        public RewardsPanelData() : this(Array.Empty<WeaponSO>(), null) { }

        public RewardsPanelData(IReadOnlyList<WeaponSO> choices, Action<WeaponSO> onSelected)
        {
            Choices = choices;
            OnSelected = onSelected;
        }
    }

    public partial class RewardsPanel : UIPanel
    {
        bool selectionMade;

        protected override void OnOpen(IUIData uiData = null)
        {
            mData = uiData as RewardsPanelData ?? new RewardsPanelData();
            selectionMade = false;
            GetComponentInChildren<RewardsPanelBox>(true).ShowChoices(mData.Choices, Select);
        }

        void Select(WeaponSO weapon)
        {
            // CORE-LOOP: remove the old panel before the callback can open the next level's panel.
            if (selectionMade) return;
            selectionMade = true;
            var onSelected = mData.OnSelected;
            CloseSelf();
            onSelected?.Invoke(weapon);
        }

        protected override void OnClose() { }
    }
}
