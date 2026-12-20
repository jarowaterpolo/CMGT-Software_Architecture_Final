using UnityEngine;

namespace JJN
{
    public class ChildForwardMovingObject : MonoBehaviour
    {
        [SerializeField]
        protected float distanceNeededToTravel;
        public float speed;
        protected Vector3 _direction;
        protected Vector3 _startPos;
        protected Vector3 _targetPos;
        
        public virtual void Setup()
        {
            _startPos = transform.position;
            _direction = transform.GetChild(0).forward;
            _targetPos = _startPos + _direction * distanceNeededToTravel;

        }
        void Start()
        {
            Setup();
        }

        void Update()
        {
            var dist = Vector3.Distance(transform.position, _targetPos);
            if (dist > 0.1f)
            {
                transform.position = Vector3.MoveTowards(transform.position, _targetPos, Time.deltaTime * speed);
            }
            else
            {
                Destroy(transform.parent.gameObject);
            }
        }
    }
}
