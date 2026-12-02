using System.Collections;
using UnityEngine;

namespace PlayerSystem.Movement
{
    public class PatrollAndChaseWhenInRange : MoveBehaviour
    {
        [SerializeField]
        private bool doDebugDraw;

        [SerializeField]
        private float patrollChangeTargetDelay = 2f;
        [SerializeField]
        private Vector2 patrollRange = new(5,5);

        private Vector3 _startPos;
        private Vector3 _patrolTagetPos;

        private bool _targetInRange;
        private Vector3 _targetPosition;

        private void Start()
        {
            _startPos = transform.position;
            StartCoroutine(SetPartolTarget());
        }
        private void Update()
        {
            _targetInRange = Vector3.Distance(transform.position, _targetPosition) < targetRange;
        }
        public void FixedUpdate()
        {
            if (_targetInRange) 
            {
                if (_targetPosition - transform.position == Vector3.zero) return;
                var look = Quaternion.LookRotation(_targetPosition - transform.position);
                look.x = 0; look.z = 0;
                //_transform.LookAt(_targetPosition);
                transform.rotation = look;
                transform.position = Vector3.MoveTowards(transform.position, _targetPosition, Time.deltaTime);
            }
            else
            {
                if (_patrolTagetPos - transform.position == Vector3.zero) return;
                var look = Quaternion.LookRotation(_patrolTagetPos - transform.position);
                look.x = 0; look.z = 0;
                //_transform.LookAt(_patrolTagetPos);
                transform.rotation = look;
                transform.position = Vector3.MoveTowards(transform.position, _patrolTagetPos, Time.deltaTime);
            }
        }
        private IEnumerator SetPartolTarget()
        {
            yield return new WaitForSeconds(patrollChangeTargetDelay);
            _patrolTagetPos = new(_startPos.x + Random.Range(-patrollRange.x, patrollRange.x), _startPos.y, _startPos.z + Random.Range(-patrollRange.y, patrollRange.y));
            StartCoroutine(SetPartolTarget());
        }
        public override void SetTargetPosition(Vector3 targetPos)
        {
            _targetPosition = targetPos;
        }

        private void OnDrawGizmos()
        {
            if (!doDebugDraw) return;
            Gizmos.color = new Color(0f, 0f, 1f, .2f); 

            // Draw the sphere.
            Gizmos.DrawSphere(transform.position, targetRange);

            // Draw wire sphere outline.
            Gizmos.color = Color.white;
            Gizmos.DrawWireSphere(transform.position, targetRange);
        }
    }
}
