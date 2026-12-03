using UnityEngine;

namespace JJN
{
    public class Meteor : ChildForwardMovingObject
    {
        public override void Setup()
        {
            base.Setup();
            _direction.x /= 3;
            _direction.z /= 3;
        }
    }
}
