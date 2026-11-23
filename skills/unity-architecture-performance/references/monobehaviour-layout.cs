using System.Threading;
using UnityEngine;

namespace GenialStudios.Gameplay.Vehicles
{
    [RequireComponent(typeof(Rigidbody))]
    public class RocketThruster : MonoBehaviour
    {
        [SerializeField] float _thrustForce = 25f, _fuelBurnRate = 1.5f;
        [SerializeField] float _ignitionDelay = 0.5f;

        Rigidbody _rigidbody;
        float _remainingFuel = 100f;
        bool _isIgnited;

        public float GetRemainingFuel() => _remainingFuel;
        public bool GetIsIgnited() => _isIgnited;

        void Awake() => _rigidbody = GetComponent<Rigidbody>();

        void FixedUpdate() => ApplyThrust();

        public async Awaitable IgniteSequenceAsync(CancellationToken cancellationToken)
        {
            await Awaitable.WaitForSecondsAsync(_ignitionDelay, cancellationToken);
            _isIgnited = true;
        }

        void ApplyThrust()
        {
            if (!_isIgnited || _remainingFuel <= 0f) return;

            _remainingFuel = Mathf.Max(0f, _remainingFuel - (_fuelBurnRate * Time.fixedDeltaTime));
            _rigidbody.AddForce(transform.up * _thrustForce, ForceMode.Acceleration);
        }
    }
}

