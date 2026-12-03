using JJN.PlayerSystem.Inventory;
using System.Collections;
using UnityEngine;

namespace JJN.Skills
{
    //[CreateAssetMenu(fileName = "Skill", menuName = "Skills/Skill")]
    public abstract class Skill : ScriptableObject
    {
        [Header("visuals")]
        public Sprite icon;

        [Header("functionality")]
        public float cooldown;
        [HideInInspector]
        public Transform caster;
        [HideInInspector]
        public bool skillOnCooldown;
        [HideInInspector]
        public bool unlocked;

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
