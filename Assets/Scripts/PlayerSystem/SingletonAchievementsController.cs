using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace JJN.Achievements
{
    public class SingletonAchievementsController : MonoBehaviour
    {
        public static SingletonAchievementsController Instance { get; private set; }

        private IAchievementService _achievementService;

        [SerializeField]
        private Achievement[] achievements;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            _achievementService = ServiceLocator.GetService<IAchievementService>();
            if (_achievementService == null)
            {
                throw new Exception("No achievement display service found.");
            }

            foreach (Achievement achievement in achievements)
            {
                achievement.Initialize();
                achievement.hasBeenDisplayed = false;
            }
        }

        private void Update()
        {
            ProcessAchievements();
        }

        private void ProcessAchievements()
        {
            foreach (Achievement achievement in achievements)
            {
                if (achievement.achieved)
                {
                    if (!achievement.hasBeenDisplayed)
                    {
                        _achievementService.DisplayAchievement(achievement);
                    }
                }
                else
                {
                    achievement.Evaluate();
                }
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            _achievementService = ServiceLocator.GetService<IAchievementService>();
            if (_achievementService == null)
            {
                throw new Exception("No achievement display service found.");
            }
        }

        private void OnEnable()
        {
            if (Instance != this) return;

            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            if (Instance != this) return;

            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }
}
