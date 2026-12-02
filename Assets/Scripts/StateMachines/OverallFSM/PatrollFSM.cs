using UnityEngine;

namespace JJN.FSM
{
    public class PatrollFSM : FSM
    {
        private AlignToState _alignToState;
        private IdleState _idleState;
        private MoveToState _moveToState;

        public PatrollFSM(Transform transform, Blackboard pBlackboard)
        {
            blackboard = pBlackboard;

            _alignToState = new(transform, blackboard);
            _idleState = new(blackboard);
            _moveToState = new(transform, blackboard);

            _idleState.transitions.Add(new(_idleState.IdleTimeReached, _alignToState));
            _alignToState.transitions.Add(new(_alignToState.AlignedWithTarget, _moveToState));
            _moveToState.transitions.Add(new(_moveToState.TargetReached, _idleState));

            _moveToState.onExit += StopMoving;
        }

        public override void Enter()
        {
            blackboard.targetPosition = blackboard.waypoints[0];
            base.Enter();
            currentState = _idleState;
            currentState.Enter();
        }

        /// <summary>
        /// Called after finishing movement.
        /// Advances the waypoint index and updates the blackboard with new target and wait _time.
        /// </summary>
        public void StopMoving()
        {
            // Loop through the waypoint array
            if (blackboard.waypointIndex < blackboard.waypoints.Count - 1)
            {
                blackboard.waypointIndex++;
            }
            else
            {
                blackboard.waypointIndex = 0;
            }

            // Update blackboard with new target and wait _time
            blackboard.targetPosition = blackboard.waypoints[blackboard.waypointIndex];
        }
    }
}
