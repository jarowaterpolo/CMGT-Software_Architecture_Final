using JJN.PlayerSystem.Inventory;
using System.Collections;
using UnityEngine;

namespace JJN.Skills
{
    public abstract class ActiveSkill : Skill
    {
        [Header("functionality")]
        public float cooldown;
        public int numToUse;
        [HideInInspector]
        public Transform caster;
        [HideInInspector]
        public bool skillOnCooldown;

        private float timeAtCast;

        public virtual void UseSkill()
        {
            skillOnCooldown = true;
            timeAtCast = Time.time;
            Debug.Log($"{name} skill used");
        }

        public virtual void DoVisualEffect()
        {

        }

        public IEnumerator Cooldown()
        {
            float currentTime = 0;
            while (currentTime < timeAtCast + cooldown)
            {
                currentTime = Time.time;
                yield return null;
            }
            skillOnCooldown = false;
        }

        private void OnEnable()
        {
            skillOnCooldown = false;
        }
    }
}
