using QFramework;
using UnityEngine;

namespace WebProject
{
    public class ExAdd : AbstractCommand
    {
        readonly float amount;

        public ExAdd(float amount)
        {
            this.amount = amount;
        }

        protected override void OnExecute()
        {
            this.GetModel<PlayerModel>().experience += Mathf.Max(0f, amount);
            this.SendEvent(new ExperienceChange());
        }
    }

    public class LevelAdd : AbstractCommand
    {
        readonly float nextThreshold;

        public LevelAdd(float nextThreshold)
        {
            this.nextThreshold = nextThreshold;
        }

        protected override void OnExecute()
        {
            // CORE-LOOP: spend only the current threshold; retain any excess experience.
            var model = this.GetModel<PlayerModel>();
            model.experience -= model.nxtlevelnedd;
            model.level++;
            model.nxtlevelnedd = nextThreshold;
            this.SendEvent(new LevelChange());
        }
    }
}
