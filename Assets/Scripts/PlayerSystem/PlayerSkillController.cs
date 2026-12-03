using PlayerSystem.Values;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace JJN.Skills
{
    public class PlayerSkillController : MonoBehaviour
    {
        [SerializeField]
        private Transform skillsParent;
        [SerializeField]
        private SkillPresenter skillPresenterPrefab;
        [SerializeField]
        private float effectDuration = 2;
        public Skill[] skills;
        private bool _devDoSkipCooldown = false;

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1) && skills[0] != null && skills[0].unlocked)
            {
                StartCoroutine(UseSkill(skills[0]));
            }

            if (Input.GetKeyDown(KeyCode.Alpha2) && skills[1] != null && skills[1].unlocked)
            {
                StartCoroutine(UseSkill(skills[1]));
            }

#if UNITY_EDITOR
            if (Input.GetKeyDown(KeyCode.F4))
            {
                _devDoSkipCooldown = !_devDoSkipCooldown;
            }
#endif
        }

        IEnumerator UseSkill(Skill skill)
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
            if (currentLvl == 3)
            {
                if (skills[0] != null)
                {
                    skills[0].unlocked = true;
                    SkillPresenter skillPresenter = Instantiate(skillPresenterPrefab);
                    skillPresenter.transform.SetParent(skillsParent);
                    skillPresenter.Init(ref skills[0], 1);

                }
            }

            if (currentLvl == 5)
            {
                if (skills[1] != null)
                {
                    skills[1].unlocked = true;
                    SkillPresenter skillPresenter = Instantiate(skillPresenterPrefab);
                    skillPresenter.transform.SetParent(skillsParent);
                    skillPresenter.Init(ref skills[1], 2);
                }
            }
        }

        private void OnEnable()
        {
            foreach (var skill in skills) 
            {
                skill.caster = transform;
                skill.unlocked = false;
            }
            _devDoSkipCooldown = false;
            PlayerXPController.OnLevelUp += OnLevelUp;
        }
        private void OnDisable()
        {
            PlayerXPController.OnLevelUp -= OnLevelUp;
        }
    }
}
