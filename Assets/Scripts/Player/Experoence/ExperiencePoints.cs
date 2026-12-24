using UnityEngine;
using QFramework;

namespace WebProject
{
    public partial class ExperiencePoints : ViewController
    {
        public float experiencePonts = 5f;
        bool collected;

        public void Init(int points)
        {
            experiencePonts = points;
        }

        // CORE-LOOP: Enter/Stay cannot collect the same pickup twice before Destroy runs.
        public bool TryCollect()
        {
            if (collected) return false;
            collected = true;
            Destroy(gameObject);
            return true;
        }
    }
}
