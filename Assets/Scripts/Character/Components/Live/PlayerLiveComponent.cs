using System;
using UnityEngine;

namespace OmniumLessons
{
    public class PlayerLiveComponent : ILiveComponent
    {
        public event Action<Character> OnCharacterDeath;
        public event Action<float, int> OnHealthChanged;  // (currentHp, maxHp)

        private Character _characterOwner;
        private float _health;

        public bool IsAlive => Health > 0;
        public int MaxHealth { get; private set; }

        public float Health
        {
            get => _health;
            private set
            {
                _health = Mathf.Clamp(value, 0f, MaxHealth);

                // Оповещаем всех подписчиков (HealthBar и др.) о любом изменении HP
                OnHealthChanged?.Invoke(_health, MaxHealth);

                if (_health <= 0)
                    SetDeath();
            }
        }

        public PlayerLiveComponent(Character characterOwner, int maxHealth = 50)
        {
            _characterOwner = characterOwner;
            MaxHealth = maxHealth;
            _health = MaxHealth;
        }

        public void GetDamage(int damage)
        {
            Health -= damage;
            Debug.Log($"Player received {damage} damage. HP: {Health}/{MaxHealth}");
        }

        private void SetDeath()
        {
            OnCharacterDeath?.Invoke(_characterOwner);
        }
    }
}
