using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WebProject
{
    [CreateAssetMenu(
    fileName = "NewEnemy",
    menuName = "Game Data/Enemy/Enemy",
    order = 1
    )]
    public class EnemySO : ScriptableObject
    {
        public string enemyID;
        //这个预制体到时候可以改一下毕竟大部分怪物只是图片不一样
        public GameObject perfab;
        public float health;
        //生成权重
        public int weight;
        
    }
}

