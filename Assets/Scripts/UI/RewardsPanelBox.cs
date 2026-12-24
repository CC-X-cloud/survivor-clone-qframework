using System;
using System.Collections.Generic;
using QFramework;
using UnityEngine;

namespace WebProject
{
    public partial class RewardsPanelBox : ViewController
    {
        [Header("单条预制体")]
        public GameObject singlePrefab;

        public void ShowChoices(IReadOnlyList<WeaponSO> choices, Action<WeaponSO> onSelected)
        {
            // CORE-LOOP: display only the candidates available for this level.
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                var child = transform.GetChild(i).gameObject;
                child.SetActive(false);
                Destroy(child);
            }

            foreach (var weapon in choices)
                Instantiate(singlePrefab, transform).GetComponent<RewardSingle>().Init(weapon, onSelected);
        }
    }
}
