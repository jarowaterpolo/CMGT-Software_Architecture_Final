using UnityEngine;

namespace JJN.Skills
{
    [CreateAssetMenu(fileName = "DamageSkill", menuName = "Skills/DamageSkill")]
    public class DamageSkill : ActiveSkill
    {
        public DamageType damageType;
        public float range;
        public int damage;
        public Vector3 spawnOffset;

        public override void UseSkill()
        {
            base.UseSkill();
        }
        public override void DoVisualEffect()
        {
            base.DoVisualEffect();
            if (damageType.effectPrefab != null)
            {
                GameObject vfx = Instantiate(damageType.effectPrefab, caster.position + spawnOffset, Quaternion.identity);

                if (vfx.TryGetComponent(out ISkillEffect skillEffect)) 
                {
                    skillEffect.Initialize(caster, this, (hitTarget) =>
                    {
                        EventBus<SkillEventData>.Publish(new(caster, this, hitTarget));
                    });
                }
            }
        }
    }
}
