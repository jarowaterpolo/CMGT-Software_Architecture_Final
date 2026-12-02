using TMPro;
using UnityEngine;

namespace JJN.FSM
{
    public class AlignToState : State
    {
        private Vector3 _targetPos;
        private Transform _transform;
        private Vector3 _direction;
        private float _rotationSign;
        private bool _aligningToMovingTarget;

        public AlignToState(Transform pTransform, Blackboard pBlackboard, bool pAligningToMovingTarget = false) 
        { 
            _transform = pTransform;
            blackboard = pBlackboard;
            _aligningToMovingTarget = pAligningToMovingTarget;
        }

        // Called when entering the state. Sets the initial target position.
        public override void Enter()
        {
            base.Enter();

            //Debug.Log($"just started using align state looking to {blackboard._targetPosition}");

            // Determine the target position (static or moving) and set it
            if (_aligningToMovingTarget)
            {
                SetTarget(blackboard.targetTransform.position);
            }
            else
            {
                SetTarget(blackboard.targetPosition);
            }
        }

        // Sets the target position and calculates the _direction and rotation sign.
        public void SetTarget(Vector3 pTargetPosition)
        {
            _targetPos = pTargetPosition;

            // Compute the normalized _direction vector toward the target
            _direction = (_targetPos - _transform.position).normalized;

            // Determine whether to rotate clockwise or counterclockwise
            _rotationSign = Mathf.Sign(Vector3.Dot(_transform.right, _direction));
        }

        // Called every frame while the state is active. Rotates the object toward the target.
        public override void Step()
        {
            base.Step();

            // If the target is moving, update its position
            if (_aligningToMovingTarget)
            {
                SetTarget(blackboard.targetTransform.position);
            }

            // Rotate around the up axis based on _direction and speed
            _transform.Rotate(_transform.up, _rotationSign * blackboard.rotateSpeed * Time.deltaTime);
        }

        private Vector3 GetCurrentDirection()
        {
            Vector3 target = _aligningToMovingTarget ? blackboard.targetTransform.position : blackboard.targetPosition;
            Vector3 flatDir = target - _transform.position;
            flatDir.y = 0f; // Prevent vertical height differences from breaking alignment
            return flatDir.normalized;
        }
        // Checks if the object is aligned within a threshold (dot product) toward the target.
        // Returns true if aligned within acceptable margin, otherwise false.
        public bool AlignedWithTarget()
        {
            // Dot product close to 1 means the object is almost facing the target _direction
            return Vector3.Dot(_transform.forward, GetCurrentDirection()) >= 0.999f;
        }
        public bool NotAlignedWithTarget()
        {
            return !AlignedWithTarget();
        }
    }
}
