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
        private ActiveSkill[] activeSkills;
        [SerializeField]
        private PassiveSkill[] passiveSkills;

        public static event Action<Skill> onUnlockSkill;

        private int _currentLvl;
        //dev
        private bool _devDoSkipCooldown = false;

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1) && activeSkills[0] != null)
            {
                TriggerSkill(activeSkills[0]);
            }

            if (Input.GetKeyDown(KeyCode.Alpha2) && activeSkills[1] != null && activeSkills[1].unlocked)
            {
                TriggerSkill(activeSkills[1]);
            }

#if UNITY_EDITOR
            if (Input.GetKeyDown(KeyCode.F4))
            {
                _devDoSkipCooldown = !_devDoSkipCooldown;
            }
#endif
        }

        private void TriggerSkill(ActiveSkill skill)
        {
            if (skill == null || !skill.unlocked) return;
            if (!_devDoSkipCooldown && skill.skillOnCooldown) return;

            skill.DoVisualEffect();
            skill.UseSkill();

            if (!_devDoSkipCooldown)
            {
                StartCoroutine(skill.Cooldown());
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
            foreach (var skill in passiveSkills)
            {
                skill.playerStat.value = 0;
            }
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
            _devDoSkipCooldown = false;
        }
    }
}
