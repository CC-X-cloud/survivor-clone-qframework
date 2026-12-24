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
        public Sprite image;
        public float health;
        //生成权重
        public int weight;

        // CORE-LOOP: enemy attack timing and damage are data-driven.
        [Min(0f)] public float attackDamage = 10f;
        [Min(0.01f)] public float attackInterval = 1f;
        public AttackStrategyBase enemyAttackWay;
        
    }
}
