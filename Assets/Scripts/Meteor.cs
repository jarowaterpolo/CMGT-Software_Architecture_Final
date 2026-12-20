using UnityEngine;

namespace JJN
{
    public class Meteor : ChildForwardMovingObject
    {
        public override void Setup()
        {
            _startPos = transform.position;
            _direction = transform.GetChild(0).forward;
            _direction.x /= 3;
            _direction.z /= 3;
            _targetPos = _startPos + _direction * distanceNeededToTravel;
        }
    }
}
