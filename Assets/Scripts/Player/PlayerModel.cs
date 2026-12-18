using QFramework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerModel : AbstractModel
{
    public float health;
    public int level;
    public float experience;
    public float nxtlevelnedd;
    public float speed;

    public PlayerModel()
    {
        health = 100;
        level = 1;
        experience = 0;
        nxtlevelnedd = 100;
        speed = 5f;
    }

    protected override void OnInit()
    {
        
    }
}
