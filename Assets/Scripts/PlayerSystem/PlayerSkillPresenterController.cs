using UnityEngine;
using UnityEngine.SceneManagement;

namespace JJN.Skills
{
    public class PlayerSkillPresenterController : MonoBehaviour
    {
        [SerializeField]
        private SkillPresenter skillPresenterPrefab;

        private Transform skillsParent;

        public void PresentSkill(Skill skill)
        {
            SkillPresenter skillPresenter = Instantiate(skillPresenterPrefab);
            skillPresenter.transform.SetParent(skillsParent);
            skillPresenter.Init(ref skill);
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            for (int i = 0; i < transform.childCount; i++)
            {
                Destroy(transform.GetChild(i).gameObject);
            }
        }

        private void OnEnable()
        {
            skillsParent = transform;
            PlayerSkillController.onUnlockSkill += PresentSkill;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            PlayerSkillController.onUnlockSkill -= PresentSkill;
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }
}
