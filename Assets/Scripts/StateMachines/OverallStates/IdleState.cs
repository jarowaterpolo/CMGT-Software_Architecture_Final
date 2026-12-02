using UnityEngine;

namespace JJN.FSM
{
    public class IdleState : State
    {
        private float _startTime;
        public IdleState(Blackboard pBlackboard)
        {
            blackboard = pBlackboard;
        }
        public override void Enter()
        {
            base.Enter();
            _startTime = Time.time;
        }
        public bool IdleTimeReached()
        {
            return Time.time > _startTime + blackboard.waitingTime;
        }
    }
}
