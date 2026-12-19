using UnityEngine;
using QFramework;
using System.Collections.Generic;

// 1.请在菜单 编辑器扩展/Namespace Settings 里设置命名空间
// 2.命名空间更改后，生成代码之后，需要把逻辑代码文件（非 Designer）的命名空间手动更改
namespace WebProject
{
	public partial class EnemySpwn : ViewController
	{
		//测试字段
		public GameObject EnemyPrefab;
		public List<EnemySO> EnemyConfig;
		
		//这是单个对象池的数量，后面可以加一个同屏总数量。
		public int maxCount = 100;
		public GenerateWaveSO generateWaveSO;
		public Transform player;

        Camera Camera;

		EnemyPoolSystems poolsSystem;

        void Start()
		{
			Camera = Camera.main;
			poolsSystem = new EnemyPoolSystems(EnemyPrefab,player,Camera,maxCount);
        }

		void Update()
		{
			GenerateLogic();
        }
	
		//生成逻辑
		void GenerateLogic()
		{
			foreach(var Wave in generateWaveSO.waveSingleSOs)
			{
				if(Time.unscaledDeltaTime > Wave.GenerateStartTime && Time.unscaledDeltaTime < Wave.GenerateEndTime)
				{
					//生成怪物逻辑注入EnemySO和玩家坐标引用
					SingleWaveGenerate(Wave);
				}
			}
		}
		void SingleWaveGenerate(WaveSingleSO Wave)
		{
			if(poolsSystem.GetCountActiveAll() > maxCount) return;
			//可以加入权重生成。
			foreach(var data in Wave.enemySO)
			{
				poolsSystem.GetPool(data).Get();
			}
		}
    }
}
