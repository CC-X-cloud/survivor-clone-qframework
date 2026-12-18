using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WebProject
{
    [CreateAssetMenu(fileName = "WaveSingle", menuName = "Game Data/Enemy/Wave/Wave Single", order = 1)]
    public class WaveSingleSO : ScriptableObject
    {
        public float GenerateStartTime;
        public float GenerateEndTime;
        public List<EnemySO> enemySO;
    }
}

