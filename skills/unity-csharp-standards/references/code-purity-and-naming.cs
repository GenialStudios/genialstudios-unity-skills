using System;
using System.Collections.Generic;
using UnityEngine;

namespace GenialStudios.Gameplay.Characters
{
    public interface IDamageable
    {
        int GetCurrentHealth();
        void ApplyDamage(int damageAmount);
    }

    public class CharacterHealth : MonoBehaviour, IDamageable
    {
        public const int MinHealth = 0;
        static int s_activeCharacterCount;

        [SerializeField] int _maxHealth = 100;
        int _currentHealth;
        bool _isInvulnerable;

        public event Action<int> OnHealthChanged;
        public event Action OnCharacterDeath;

        public int GetCurrentHealth() => _currentHealth;
        public int GetMaxHealth() => _maxHealth;
        public bool GetIsInvulnerable() => _isInvulnerable;

        public void SetIsInvulnerable(bool value) => _isInvulnerable = value;

        void Awake() => _currentHealth = _maxHealth;

        void OnEnable() => s_activeCharacterCount++;

        void OnDisable() => s_activeCharacterCount--;

        /// <include file='Docs/CharacterHealth.xml' path='docs/members[@name="ApplyDamage"]/summary/*' />
        public void ApplyDamage(int damageAmount)
        {
            if (_isInvulnerable || damageAmount <= 0 || _currentHealth <= MinHealth) return;

            SetCurrentHealth(Mathf.Clamp(_currentHealth - damageAmount, MinHealth, _maxHealth));
        }

        public void HealTargets(List<IDamageable> damageableTargets, int healAmount)
        {
            foreach (IDamageable damageableTarget in damageableTargets)
            {
                damageableTarget.ApplyDamage(-healAmount);
            }
        }

        void SetCurrentHealth(int value)
        {
            _currentHealth = value;
            OnHealthChanged?.Invoke(_currentHealth);

            if (_currentHealth == MinHealth) OnCharacterDeath?.Invoke();
        }
    }
}

