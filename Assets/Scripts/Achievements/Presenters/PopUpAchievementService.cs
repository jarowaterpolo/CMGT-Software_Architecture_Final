using UnityEngine;

namespace JJN.Achievements
{
    public class PopUpAchievementService : MonoBehaviour, IAchievementService
    {
        [SerializeField]
        private AchievementPresenter achievementPresenter;
        public void DisplayAchievement(Achievement achievement)
        {
            achievementPresenter.SetUI(achievement);
            var achievementStr = $"{achievement.name} reached by {achievement.description} \n";
            Debug.Log(achievementStr);
            achievement.hasBeenDisplayed = true;
        }
    }
}