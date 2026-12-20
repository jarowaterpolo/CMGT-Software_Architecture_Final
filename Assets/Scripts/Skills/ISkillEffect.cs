using System;
using UnityEngine;

namespace JJN.Skills
{
    public interface ISkillEffect
    {
        void Initialize(Transform caster, DamageSkill skill, Action<GameObject> onTriggerDamage);
    }
}
