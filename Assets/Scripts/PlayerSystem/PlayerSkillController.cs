using PlayerSystem.Values;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace JJN.Skills
{
    public class PlayerSkillController : MonoBehaviour
    {
        [SerializeField]
        private Transform skillsParent;
        [SerializeField]
        private SkillPresenter skillPresenterPrefab;
        [SerializeField]
        private float effectDuration = 1.5f;

        [SerializeField]
        private ActiveSkill[] activeSkills;
        [SerializeField]
        private PassiveSkill[] passiveSkills;

        public static event Action<Skill> onUnlockSkill;

        private int _currentLvl;
        //dev
        private bool _devDoSkipCooldown = false;

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1) && activeSkills[0] != null && activeSkills[0].unlocked)
            {
                StartCoroutine(UseSkill(activeSkills[0]));
            }

            if (Input.GetKeyDown(KeyCode.Alpha2) && activeSkills[1] != null && activeSkills[1].unlocked)
            {
                StartCoroutine(UseSkill(activeSkills[1]));
            }

#if UNITY_EDITOR
            if (Input.GetKeyDown(KeyCode.F4))
            {
                _devDoSkipCooldown = !_devDoSkipCooldown;
            }
#endif
        }

        IEnumerator UseSkill(ActiveSkill skill)
        {
            if (!_devDoSkipCooldown)
            {
                if (!skill.skillOnCooldown)
                {
                    skill.DoVisualEffect();
                    yield return new WaitForSeconds(effectDuration);
                    skill.UseSkill();
                    StartCoroutine(skill.Cooldown());
                }
            }
            else
            {
                skill.DoVisualEffect();
                yield return new WaitForSeconds(effectDuration);
                skill.UseSkill();
            }
        }

        public void OnLevelUp(int currentLvl, int maxLvl)
        {
            _currentLvl = currentLvl;
            var idToFind = _currentLvl - 2;
            Skill skillToUnlock = null;

            foreach (var skill in activeSkills)
            {
                if (skill.id == idToFind)
                {
                    skillToUnlock = skill;
                }
            }

            foreach (var skill in passiveSkills) 
            {
                if (skill.id == idToFind)
                {
                    skillToUnlock = skill;
                }
            }
            UnlockSkill(skillToUnlock);
        }

        private void UnlockSkill(Skill skill)
        {
            if (skill != null)
            {
                skill.unlocked = true;
                if (skill is PassiveSkill passiveSkill)
                {
                    passiveSkill.playerStat.value = passiveSkill.buffValue;
                }
                if (skill is ActiveSkill activeSkill)
                {
                    activeSkill.caster = transform;
                }
                onUnlockSkill.Invoke(skill);
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            for (int i = 3; i < _currentLvl + 1; i++) 
            {
                var idToFind = i - 2;
                Skill skillToUnlock = null;

                foreach (var skill in activeSkills)
                {
                    if (skill.id == idToFind)
                    {
                        skillToUnlock = skill;
                    }
                }

                foreach (var skill in passiveSkills)
                {
                    if (skill.id == idToFind)
                    {
                        skillToUnlock = skill;
                    }
                }
                UnlockSkill(skillToUnlock);
            }
        }

        private void OnEnable()
        {
            PlayerXPController.OnLevelUp += OnLevelUp;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        private void OnDisable()
        {
            PlayerXPController.OnLevelUp -= OnLevelUp;
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnApplicationQuit()
        {
            foreach (var skill in activeSkills) 
            {
                skill.caster = transform;
                skill.unlocked = false;
            }
            foreach (var skill in passiveSkills)
            {
                skill.playerStat.value = 0;
            }
            _devDoSkipCooldown = false;
        }
    }
}
