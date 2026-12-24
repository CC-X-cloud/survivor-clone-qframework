using QFramework;
using UnityEngine;

namespace WebProject
{
    public partial class EnemySpwn : ViewController
    {
        public GameObject EnemyPrefab;
        [Min(1)] public int maxCount = 100;
        [Min(0.01f)] public float spawnInterval = 0.5f;
        public GenerateWaveSO generateWaveSO;
        public Transform player;

        EnemyPoolSystems poolsSystem;
        float elapsedTime;
        float[] nextSpawnTimes;

        void Start()
        {
            poolsSystem = new EnemyPoolSystems(EnemyPrefab, player, Camera.main, maxCount);
            var waves = generateWaveSO.waveSingleSOs;
            nextSpawnTimes = new float[waves.Count];
            for (int i = 0; i < waves.Count; i++)
                nextSpawnTimes[i] = waves[i].GenerateStartTime;
        }

        void Update()
        {
            // CORE-LOOP: wave windows use elapsed play time, with one batch per spawn interval.
            if (Time.timeScale <= 0f) return;
            elapsedTime += Time.deltaTime;
            int active = poolsSystem.GetCountActiveAll();
            if (active >= maxCount) return;

            var waves = generateWaveSO.waveSingleSOs;
            for (int i = 0; i < nextSpawnTimes.Length; i++)
            {
                var wave = waves[i];
                if (elapsedTime < nextSpawnTimes[i] || elapsedTime >= wave.GenerateEndTime) continue;

                nextSpawnTimes[i] = elapsedTime + Mathf.Max(0.01f, spawnInterval);
                foreach (var enemy in wave.enemySO)
                {
                    if (active >= maxCount) return;
                    poolsSystem.GetPool(enemy).Get();
                    active++;
                }
            }
        }
    }
}
