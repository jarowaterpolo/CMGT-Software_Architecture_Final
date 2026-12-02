using JJN.PlayerSystem.Inventory;
using UnityEngine;

namespace JJN.FSM
{
    public class BossSeekAndAttackFSM : FSM
    {
        //standard
        private AlignToState _alignToState;
        private MoveToState _moveToState;
        private AttackState _attackState;
        //boss
        private float _originalAttackDelay;

        private Transform _transform;

        public BossSeekAndAttackFSM(Transform transform, Blackboard pBlackboard)
        {
            blackboard = pBlackboard;

            _transform = transform;

            _alignToState = new(transform, blackboard, true);
            _moveToState = new(transform, blackboard, true);
            _attackState = new(transform, blackboard);

            _alignToState.transitions.Add(new(() => { return AttackTargetFound() && _alignToState.AlignedWithTarget(); }, _attackState));
            _alignToState.transitions.Add(new(() => { return AttackTargetLost() && _alignToState.AlignedWithTarget(); }, _moveToState));

            _moveToState.transitions.Add(new(AttackTargetFound, _alignToState));
            _moveToState.transitions.Add(new(_alignToState.NotAlignedWithTarget, _alignToState));

            _attackState.transitions.Add(new(_attackState.FinishedAttacking, _alignToState));

            _originalAttackDelay = blackboard.attackDelay;
        }

        public override void Enter()
        { 
            blackboard.targetPosition = blackboard.targetTransform.position;
            base.Enter();
            currentState = _alignToState;
            currentState.Enter();
        }

        public override void Step()
        {
            base.Step();

            if (blackboard.hp <= blackboard.maxHP * .15f)
            {
                blackboard.attackDelay = _originalAttackDelay * .5f;
            }
            else if (blackboard.hp <= blackboard.maxHP * .25f)
            {
                blackboard.attackDelay = _originalAttackDelay * .7f;
            }
            else if (blackboard.hp <= blackboard.maxHP * .5f)
            {
                blackboard.attackDelay = _originalAttackDelay * .8f;
            }
        }

        // Returns true if the player is close enough to attack and is visible.
        private bool AttackTargetFound()
        {
            return Vector3.Distance(_transform.position, blackboard.targetTransform.position) <= blackboard.weapon.Range;
        }

        // Returns true if the player moved out of attack range or became hidden.
        private bool AttackTargetLost()
        {
            return !AttackTargetFound();
        }
    }
}
