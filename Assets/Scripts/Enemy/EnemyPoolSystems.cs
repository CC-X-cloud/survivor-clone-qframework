using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;


namespace WebProject
{
    public class EnemyPoolSystems
{
    GameObject EnemyPerfab;
    //这里引用玩家的Transform，我感觉是有点问题的但是现在想不出来 2026/12/16
    Transform Player;
    Camera camera;
    int maxCount;

    GeneratePositCalculate calculate;
    Dictionary<string,ObjectPool<GameObject>> EnemyPools = new Dictionary<string, ObjectPool<GameObject>>();
    public EnemyPoolSystems(GameObject Perfab,Transform player,Camera camera,int maxCount)
    {
        this.EnemyPerfab = Perfab;
        this.Player = player;
        this.camera = camera;
        this.maxCount = maxCount;
        calculate = new GeneratePositCalculate(camera);
    }
    
    
    public ObjectPool<GameObject> GetPool(EnemySO data)
    {
        if (EnemyPools.ContainsKey(data.enemyID))
        {
            return EnemyPools[data.enemyID];
        }
        else
        {
            ObjectPool<GameObject> pool = null;
            pool = new ObjectPool<GameObject>(
                createFunc: () => {
                    var obj = GameObject.Instantiate(EnemyPerfab);
                    Enemy enemyComp = obj.GetComponent<Enemy>();
                    //这里初始化可能有问题无法依赖注入需要的对象池
                    enemyComp.Init(Player,data,pool);
                    enemyComp.SetPos(calculate.AroundGenerate());
                    return obj;
                    },
                actionOnGet: (obj) =>
                {
                    obj.SetActive(true);
                    obj.GetComponent<Enemy>().SetPos(calculate.AroundGenerate());
                },
                actionOnRelease: (obj) => obj.SetActive(false),
                actionOnDestroy: obj => GameObject.Destroy(obj),
                true,16,maxCount
            );
            EnemyPools[data.enemyID] = pool;
            return pool;
        }
    }
    public int GetCountActiveAll()
    {
        int countActiveAll = 0;
        foreach(var pool in EnemyPools)
        {
            countActiveAll += pool.Value.CountActive;
        }
        return countActiveAll;
    }

    public int GetCountAll()
    {
        int countAll = 0;
        foreach(var pool in EnemyPools)
        {
            countAll += pool.Value.CountAll;
        }
        return countAll;
    }
}

}
