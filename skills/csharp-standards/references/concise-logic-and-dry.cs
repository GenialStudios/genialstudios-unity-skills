using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace GenialStudios.Gameplay.Movement
{
    public class AgentLocomotion : MonoBehaviour
    {
        [SerializeField] NavMeshAgent _navMeshAgent;
        [SerializeField] float _normalSpeed = 4.5f, _ladderSpeed = 2f;

        readonly List<Transform> _trackedWaypoints = new List<Transform>(16);
        bool _isActive;
        bool _isGrounded;
        bool _isOnLadder;

        public void SetIsMoving(bool isMoving) => _navMeshAgent.enabled = isMoving;

        public void UpdateMovement()
        {
            if (!_isActive || !_isGrounded) return;

            _navMeshAgent.speed = _isOnLadder ? _ladderSpeed : _normalSpeed;
        }

        public void SyncWaypointRegistration(Transform waypoint, bool shouldTrack)
        {
            _trackedWaypoints.Remove(waypoint);
            if (shouldTrack) _trackedWaypoints.Add(waypoint);
        }
    }
}

