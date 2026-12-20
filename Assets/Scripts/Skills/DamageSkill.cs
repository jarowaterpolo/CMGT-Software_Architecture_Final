using UnityEngine;

namespace JJN.Skills
{
    [CreateAssetMenu(fileName = "DamageSkill", menuName = "Skills/DamageSkill")]
    public class DamageSkill : ActiveSkill
    {
        public DamageType damageType;
        public float range;
        public int damage;
        public override void UseSkill()
        {
            base.UseSkill();
            EventBus<SkillEventData>.Publish(new(caster, this));
        }
        public override void DoVisualEffect()
        {
            base.DoVisualEffect();
            if (damageType.effectPrefab != null)
            {
                switch (damageType.name)
                {
                    case "Earth": 
                        Instantiate(damageType.effectPrefab, caster.position + Vector3.up * 10, Quaternion.identity);
                        break;

                    case "Fire":
                        Instantiate(damageType.effectPrefab, caster.position + Vector3.down, Quaternion.identity);
                        break;
                }
            }
        }
    }
}
