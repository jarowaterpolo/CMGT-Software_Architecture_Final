using JJN.ScriptableObjects;
using UnityEngine;

namespace JJN.Skills
{
    [CreateAssetMenu(fileName = "PassiveSkill", menuName = "Skills/PassiveSkill")]
    public class PassiveSkill : Skill
    {
        [Header("functionality")]
        public int buffValue;
        public IntValueWithAction playerStat;
    }
}
