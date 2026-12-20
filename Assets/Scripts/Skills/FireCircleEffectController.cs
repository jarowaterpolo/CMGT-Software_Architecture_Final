using System;
using System.Collections.Generic;
using UnityEngine;

namespace JJN.Skills
{
    public class FireCircleEffectController : MonoBehaviour, ISkillEffect
    {
        private float _currentRadius;
        private float _maxRange;
        private float _expandSpeed;
        private Action<GameObject> _onTriggerDamage;
        private HashSet<GameObject> _hitEnemies = new HashSet<GameObject>();

        public void Initialize(Transform caster, DamageSkill skill, Action<GameObject> onTriggerDamage)
        {
            _maxRange = skill.range;
            _onTriggerDamage = onTriggerDamage;

            if (transform.childCount > 0)
            {
                var firstChild = transform.GetChild(0);
                _currentRadius = Vector3.Distance(transform.position, firstChild.position);

                var moveComponent = firstChild.GetComponent<ChildForwardMovingObject>();
                _expandSpeed = moveComponent.speed;
            }
        }

        private void Update() 
        {
            if (_currentRadius >= _maxRange) return;

            _currentRadius += _expandSpeed * Time.deltaTime;

            Collider[] hits = Physics.OverlapSphere(transform.position, _currentRadius);
            foreach (var hit in hits) 
            { 
                if (!_hitEnemies.Contains(hit.gameObject))
                {
                    _hitEnemies.Add(hit.gameObject);
                    _onTriggerDamage?.Invoke(hit.gameObject);
                }
            }
        }
    }
}
