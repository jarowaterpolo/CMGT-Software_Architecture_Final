using JJN.ItemSystem;
using System;
using UnityEngine;

namespace JJN.FSM
{
    public class AttackState : State
    {
        private Transform _transform;
        private float _attackStartTime;
        public AttackState(Transform transform, Blackboard pBlackboard)
        {
            _transform = transform;
            blackboard = pBlackboard;
        }
        public override void Enter()
        {
            base.Enter();
            _attackStartTime = Time.time;
            EventBus<AttackEventData>.Publish(new AttackEventData(blackboard.weapon, 0, _transform.gameObject));
            //Debug.Log($"{_transform.gameObject.name} is attacking {blackboard.targetTransform.gameObject.name}");
        }
        public bool FinishedAttacking()
        {
            return Time.time > _attackStartTime + blackboard.attackDelay;
        }
    }
}
