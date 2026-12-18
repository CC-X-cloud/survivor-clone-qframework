using UnityEngine;
using QFramework;

// 1.请在菜单 编辑器扩展/Namespace Settings 里设置命名空间
// 2.命名空间更改后，生成代码之后，需要把逻辑代码文件（非 Designer）的命名空间手动更改
namespace WebProject
{
	public partial class RewardsPanelBox : ViewController
	{
		[Header("单条预制体")]
		public GameObject singlePrefab;

        EquipmentSystem equipmentSystem;

        void Start()
		{
            //开始的时候，先把所有的子物体删除
			for (int i = transform.childCount - 1; i >= 0; i--)
			{
				Destroy(transform.GetChild(i).gameObject);
            }
            // 获取所有的武器数据，然后从其中抽3个武器数据，生成对应的UI
            equipmentSystem = this.GetSystem<EquipmentSystem>();
            for (int i = 0; i < 3; i++)
            {
                WeaponBase weaponSO;
                equipmentSystem.RandomGetWeaponData(out weaponSO);
                // 生成对应的UI
                GameObject obj = Instantiate(singlePrefab, transform);
                obj.GetComponent<RewardSingle>().Init(weaponSO,equipmentSystem);
            }
        }
    }
}
