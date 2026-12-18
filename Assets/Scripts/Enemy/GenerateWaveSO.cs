using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WebProject
{
    [CreateAssetMenu(fileName = "GenerateWaveSO", menuName = "Game Data/Enemy/Wave/Generate Wave", order = 1)]
    public class GenerateWaveSO : ScriptableObject
    {
        public List<WaveSingleSO> waveSingleSOs;
    }

}
