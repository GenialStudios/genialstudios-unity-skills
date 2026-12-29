using System;
using Unity.Cinemachine;
using Unity.Cinemachine.TargetTracking;
using UnityEngine;

namespace GenialStudios.CameraSystem
{
    public sealed class CinemachineWorldRigController : MonoBehaviour
    {
        const int InactivePriority = 0;
        const int ExplorationPriority = 10;
        const int StationPriority = 20;
        const int FocusPriority = 30;
        const int VictoryPriority = 35;

        CinemachineCamera _explorationCamera;
        CinemachineFollow _explorationFollow;
        CinemachineCamera _stationCamera;
        CinemachineCamera _focusCamera;
        CinemachineCamera _victoryCamera;
        Transform _stationAnchor;
        Transform _stationLookAnchor;
        Transform _avatarTransform;
        Vector3 _stationCenter;
        float _currentExplorationYawDegrees;
        float _targetExplorationYawDegrees;
        bool _isStationFramed;
        bool _isFocusActive;
        bool _isVictoryActive;

        public event Action<string> OnActiveCameraModeChanged;

        public bool GetIsStationFramed() => _isStationFramed;

        public bool GetIsFocusActive() => _isFocusActive;

        public void InitializeRig(Transform avatarTransform, Transform rigParent)
        {
            _avatarTransform = avatarTransform;
            _stationAnchor = new GameObject("StationCameraAnchor").transform;
            _stationAnchor.SetParent(rigParent, false);
            _stationLookAnchor = new GameObject("StationLookAnchor").transform;
            _stationLookAnchor.SetParent(rigParent, false);

            _explorationCamera = CreateFollowCamera(
                "CM_ExplorationFollow",
                rigParent,
                ExplorationPriority,
                _avatarTransform,
                _avatarTransform,
                new Vector3(0f, 9.5f, -11.5f),
                new Vector3(0f, 1.35f, 1.2f),
                44f,
                out _explorationFollow);

            _stationCamera = CreateFollowCamera(
                "CM_StationFrontal",
                rigParent,
                InactivePriority,
                _stationAnchor,
                _stationLookAnchor,
                new Vector3(0f, 8.8f, -12.6f),
                new Vector3(0f, 1.55f, 0.8f),
                42f,
                out _);

            _focusCamera = CreateStaticCamera("CM_MediaFocus", rigParent, InactivePriority, 38f);
            _victoryCamera = CreateStaticCamera("CM_VictoryCelebration", rigParent, InactivePriority, 40f);
        }

        public void SetDesiredExplorationYaw(float yawDegrees) => _targetExplorationYawDegrees = yawDegrees;

        public void SetStationSoftLock(bool active, Vector3 stationCenter)
        {
            _isStationFramed = active;
            _stationCenter = stationCenter;
            RefreshPriorities();
        }

        public void SetFocusPose(bool active, Vector3 position, Quaternion rotation)
        {
            _isFocusActive = active;
            if (active && _focusCamera != null)
            {
                _focusCamera.transform.SetPositionAndRotation(position, rotation);
            }

            RefreshPriorities();
        }

        public void SetVictoryPose(bool active, Vector3 position, Quaternion rotation)
        {
            _isVictoryActive = active;
            if (active && _victoryCamera != null)
            {
                _victoryCamera.transform.SetPositionAndRotation(position, rotation);
            }

            RefreshPriorities();
        }

        void LateUpdate()
        {
            if (_explorationFollow != null)
            {
                _currentExplorationYawDegrees = Mathf.LerpAngle(
                    _currentExplorationYawDegrees,
                    _targetExplorationYawDegrees,
                    Mathf.Clamp01(Time.deltaTime * 2.4f));

                Quaternion yawRotation = Quaternion.Euler(0f, _currentExplorationYawDegrees, 0f);
                _explorationFollow.FollowOffset = yawRotation * new Vector3(0f, 9.5f, -11.5f);
            }

            if (_isStationFramed && _avatarTransform != null && _stationAnchor != null && _stationLookAnchor != null)
            {
                float clampedParallaxX = Mathf.Clamp(_avatarTransform.position.x - _stationCenter.x, -3.5f, 3.5f) * 0.32f;
                _stationAnchor.position = _stationCenter + new Vector3(clampedParallaxX, 0f, 0f);
                _stationLookAnchor.position = _stationCenter + new Vector3(clampedParallaxX * 0.45f, 0f, 0.6f);
            }
        }

        void RefreshPriorities()
        {
            if (_victoryCamera != null)
            {
                _victoryCamera.Priority.Value = _isVictoryActive ? VictoryPriority : InactivePriority;
            }

            if (_focusCamera != null)
            {
                _focusCamera.Priority.Value = _isFocusActive ? FocusPriority : InactivePriority;
            }

            if (_stationCamera != null)
            {
                _stationCamera.Priority.Value = _isStationFramed ? StationPriority : InactivePriority;
            }

            if (_explorationCamera != null)
            {
                _explorationCamera.Priority.Value = ExplorationPriority;
            }

            string modeName = _isVictoryActive
                ? "Victory"
                : (_isFocusActive ? "Focus" : (_isStationFramed ? "StationFrontal" : "Exploration"));
            OnActiveCameraModeChanged?.Invoke(modeName);
        }

        static CinemachineCamera CreateFollowCamera(
            string objectName,
            Transform parent,
            int priority,
            Transform trackingTarget,
            Transform lookAtTarget,
            Vector3 followOffset,
            Vector3 aimOffset,
            float fieldOfView,
            out CinemachineFollow followComponent)
        {
            GameObject camObj = new GameObject(objectName);
            camObj.transform.SetParent(parent, false);
            CinemachineCamera cmCamera = camObj.AddComponent<CinemachineCamera>();
            cmCamera.Priority.Value = priority;

            CameraTarget target = cmCamera.Target;
            target.TrackingTarget = trackingTarget;
            target.LookAtTarget = lookAtTarget;
            target.CustomLookAtTarget = lookAtTarget != null && lookAtTarget != trackingTarget;
            cmCamera.Target = target;

            LensSettings lens = cmCamera.Lens;
            lens.FieldOfView = fieldOfView;
            cmCamera.Lens = lens;

            followComponent = camObj.AddComponent<CinemachineFollow>();
            followComponent.FollowOffset = followOffset;
            TrackerSettings tracker = followComponent.TrackerSettings;
            tracker.BindingMode = BindingMode.WorldSpace;
            tracker.PositionDamping = new Vector3(0.45f, 0.60f, 0.55f);
            followComponent.TrackerSettings = tracker;

            CinemachineRotationComposer composer = camObj.AddComponent<CinemachineRotationComposer>();
            composer.TargetOffset = aimOffset;
            composer.Damping = new Vector2(0.35f, 0.35f);
            return cmCamera;
        }

        static CinemachineCamera CreateStaticCamera(
            string objectName,
            Transform parent,
            int priority,
            float fieldOfView)
        {
            GameObject camObj = new GameObject(objectName);
            camObj.transform.SetParent(parent, false);
            CinemachineCamera cmCamera = camObj.AddComponent<CinemachineCamera>();
            cmCamera.Priority.Value = priority;
            LensSettings lens = cmCamera.Lens;
            lens.FieldOfView = fieldOfView;
            cmCamera.Lens = lens;
            return cmCamera;
        }
    }
}
