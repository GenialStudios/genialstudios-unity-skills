using System;
using Unity.Netcode;
using UnityEngine;

namespace GenialStudios.Networking.Combat
{
    public class NetworkHealthController : NetworkBehaviour
    {
        public const int MinHealth = 0;

        [SerializeField] int _maxHealth = 100;
        [SerializeField] float _maxInteractionDistance = 4f;

        readonly NetworkVariable<int> _currentHealth = new NetworkVariable<int>(
            100,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

        public event Action<int> OnHealthUpdated;
        public event Action OnLocalPlayerSpawned;

        public int GetCurrentHealth() => _currentHealth.Value;

        public override void OnNetworkSpawn()
        {
            if (IsServer) _currentHealth.Value = _maxHealth;

            _currentHealth.OnValueChanged += HandleHealthChanged;
            HandleHealthChanged(MinHealth, _currentHealth.Value);

            if (IsOwner) OnLocalPlayerSpawned?.Invoke();
        }

        public override void OnNetworkDespawn() => _currentHealth.OnValueChanged -= HandleHealthChanged;

        public void ApplyServerDamage(int damageAmount)
        {
            if (!IsServer || damageAmount <= 0) return;

            _currentHealth.Value = Mathf.Clamp(_currentHealth.Value - damageAmount, MinHealth, _maxHealth);
            PlayHitFeedbackRpc();
        }

        [Rpc(SendTo.Server)]
        public void RequestHealStationUseRpc(Vector3 stationPosition, int requestedHealAmount)
        {
            if (requestedHealAmount <= 0) return;
            if (Vector3.Distance(transform.position, stationPosition) > _maxInteractionDistance) return;

            _currentHealth.Value = Mathf.Clamp(_currentHealth.Value + requestedHealAmount, MinHealth, _maxHealth);
        }

        [Rpc(SendTo.ClientsAndHost)]
        void PlayHitFeedbackRpc() => OnHealthUpdated?.Invoke(_currentHealth.Value);

        void HandleHealthChanged(int previousValue, int newValue) => OnHealthUpdated?.Invoke(newValue);
    }
}

