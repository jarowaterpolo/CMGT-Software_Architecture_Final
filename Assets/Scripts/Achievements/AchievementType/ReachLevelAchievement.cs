using PlayerSystem.Values;
using UnityEngine;

namespace JJN.Achievements
{
    [CreateAssetMenu(fileName = "ReachLevelAchievement", menuName = "Achievements/ReachLevelAchievement")]
    public class ReachLevelAchievement : Achievement
    {
        [SerializeField]
        private int lvlToReach;

        private int _currentLvl;

        void SetLvl(int currentLvl, int maxLvl)
        {
            //Debug.Log("achievement reached lvl");
            _currentLvl = currentLvl;
        }
        public override void Initialize()
        {
            base.Initialize();
            _currentLvl = 0;
            PlayerXPController.OnLevelUp += SetLvl;
        }
        public override void Evaluate()
        {
            if (achieved) return;

            if (_currentLvl >= lvlToReach)
            {
                AchieveAchievement();
                PlayerXPController.OnLevelUp -= SetLvl;
            }
        }
    }
}
