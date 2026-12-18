using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using WebProject;

public class EnemyPoolSystems
{
    GameObject EnemyPerfab;
    //这里引用玩家的Transform，我感觉是有点问题的但是现在想不出来 2026/12/16
    Transform Player;

    public EnemyPoolSystems(GameObject Perfab,Transform player)
    {
        this.EnemyPerfab = Perfab;
        this.Player = player;
    }
    Dictionary<string,ObjectPool<GameObject>> EnemyPools = new Dictionary<string, ObjectPool<GameObject>>();
    
    public ObjectPool<GameObject> GetPool(EnemySO data)
    {
        if (EnemyPools.ContainsKey(data.enemyID))
        {
            return EnemyPools[data.enemyID];
        }
        else
        {
            ObjectPool<GameObject> pool = new ObjectPool<GameObject>(
                createFunc: () => {
                    var obj = GameObject.Instantiate(EnemyPerfab);
                    Enemy enemyComp = obj.AddComponent<Enemy>();
                    enemyComp.Init(Player,data);
                    return obj;
                    },
                actionOnGet: (obj) => obj.SetActive(true),
                actionOnRelease: (obj) => obj.SetActive(false),
                actionOnDestroy: obj => GameObject.Destroy(obj),
                true,10,100
            );
            EnemyPools[data.enemyID] = pool;
            return pool;
        }
    }

}
