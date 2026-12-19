using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WebProject
{
    [System.Serializable]
    public struct WaveSingleSO
    {
        public float GenerateStartTime;
        public float GenerateEndTime;
        public List<EnemySO> enemySO;
    }
}

