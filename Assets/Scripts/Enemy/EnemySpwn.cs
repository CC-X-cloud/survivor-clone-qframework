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


		public GenerateWaveSO generateWaveSO;
		public Transform player;

        Camera Camera;

		EnemyPoolSystems poolsSystem;

		int cnt = 0;
        void Start()
		{
			poolsSystem = new EnemyPoolSystems(EnemyPrefab,player);
			Camera = Camera.main;
        }

		void Update()
		{
			GenerateLogic();
        }
	
		Vector3 AroundGenerate()
		{
			float halfHeight = Camera.orthographicSize;
			float halfWidth = halfHeight * Camera.aspect;

			float radius = Mathf.Sqrt(halfWidth * halfWidth + halfHeight * halfHeight) + 1.0f;

			float RandomAngle = Random.Range(0f, 360f);

			float x = radius * Mathf.Cos(RandomAngle * Mathf.Deg2Rad);
			float y = radius * Mathf.Sin(RandomAngle * Mathf.Deg2Rad);

			Vector3 spawnPosition = new Vector3(x, y, 0f);
			return spawnPosition;
        }
		//生成逻辑
		void GenerateLogic()
		{
			foreach(var Wave in generateWaveSO.waveSingleSOs)
			{
				if(Time.unscaledDeltaTime > Wave.GenerateStartTime && Time.unscaledDeltaTime < Wave.GenerateStartTime)
				{
					//生成怪物逻辑注入EnemySO和玩家坐标引用
					SingleWaveGenerate(Wave);
				}
			}
		}
		void SingleWaveGenerate(WaveSingleSO Wave)
		{
			foreach(var data in Wave.enemySO)
			{
				poolsSystem.GetPool(data).Get();
			}
		}
    }
}
