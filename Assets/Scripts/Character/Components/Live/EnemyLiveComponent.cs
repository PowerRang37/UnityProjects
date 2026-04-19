using System;
using UnityEngine;

namespace OmniumLessons
{
    public class EnemyLiveComponent : ILiveComponent
    {
        public event Action<Character> OnCharacterDeath;
        public event Action<float, int> OnHealthChanged;  // (currentHp, maxHp)

        private Character _characterOwner;
        private Animator _animator;
        private float _health;

        public bool IsAlive => Health > 0;
        public int MaxHealth { get; private set; }

        public float Health
        {
            get => _health;
            private set
            {
                _health = Mathf.Clamp(value, 0f, MaxHealth);
                OnHealthChanged?.Invoke(_health, MaxHealth);

                if (_health <= 0)
                    OnCharacterDeath?.Invoke(_characterOwner);
            }
        }

        public EnemyLiveComponent(Character characterOwner, int maxHealth = 100)
        {
            _characterOwner = characterOwner;
            MaxHealth = maxHealth;
            _health = MaxHealth;
            _animator = characterOwner.GetComponentInChildren<Animator>();
        }

        public void GetDamage(int damage)
        {
            if (!IsAlive) return;

            Health -= damage;

            if (IsAlive)
                _animator?.SetTrigger("IsHit");
        }
    }
}
