using QFramework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WebProject
{
    public class ExAdd : AbstractCommand
    {
        float addVal;
        public ExAdd(float addVal) { 
            this.addVal = addVal;
        }
        protected override void OnExecute()
        {
            
            this.GetModel<PlayerModel>().experience += addVal;
            this.SendEvent(new ExperienceChange());
        }
    }
    public class LevelAdd : AbstractCommand
    {
        float nextNeed;
        public LevelAdd(float nextNeed)
        {
            this.nextNeed = nextNeed;
        }

        protected override void OnExecute()
        {
            this.GetModel<PlayerModel>().level++;
            this.GetModel<PlayerModel>().experience = 0;
            this.GetModel<PlayerModel>().nxtlevelnedd = nextNeed;
            this.SendEvent(new LevelChange());
            this.SendEvent<ExperienceChange>();
        }
    }
}

