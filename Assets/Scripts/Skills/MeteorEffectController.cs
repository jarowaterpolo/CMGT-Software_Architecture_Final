using System;
using UnityEngine;

namespace JJN.Skills
{
    public class MeteorEffectController : MonoBehaviour, ISkillEffect
    {
        [SerializeField]
        private float impactOffsetY = 0.5f;
        private Transform _caster;
        private Action<GameObject> _onTriggerDamage;
        private bool _hasMadeInpact;

        public void Initialize(Transform caster, DamageSkill skill, Action<GameObject> onTriggerDamage)
        {
            _caster = caster;
            _onTriggerDamage = onTriggerDamage;
        }

        private void Update() 
        {
            if (_hasMadeInpact || transform.childCount == 0) return;

            var currentY = transform.GetChild(0).position.y;
            if (currentY < _caster.position.y + impactOffsetY)
            {
                Debug.Log($"Meteor impacted at Y: {currentY}, Caster Y: {_caster.position.y}");
                _hasMadeInpact = true;
                _onTriggerDamage?.Invoke(null);
            }
        }
    }
}
