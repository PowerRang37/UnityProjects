using System.Collections.Generic;
using UnityEngine;

namespace OmniumLessons
{
    public class CharacterAttackComponent : IAttackComponent
    {
        private float _lockDamageTimeMax => _characterData.AttackCooldown;
        private float _lockDamageTime = 0;
        private CharacterData _characterData;
        private Animator _animator;

        private const float AttackRadius = 3f;
        private const float AttackAngle = 150f;

        public int Damage => 5;

        public void Initialize(CharacterData characterData)
        {
            _characterData = characterData;
            _animator = characterData.CharacterTransform
                            .GetComponentInChildren<Animator>();
        }

        public void MakeDamage(Character damageTarget)
        {
            if (_lockDamageTime > 0) return;
            if (damageTarget == null || damageTarget.LiveComponent == null) return;
            if (!damageTarget.LiveComponent.IsAlive) return;

            _animator?.SetTrigger("IsAttacking");
            damageTarget.LiveComponent.GetDamage(Damage);
            _lockDamageTime = _lockDamageTimeMax;
        }

        public void MakeDamageArea(Transform attackerTransform, Vector3 attackDirection)
        {
            if (_lockDamageTime > 0) return;

            var activeCharacters = GameManager.Instance?.CharacterFactory?.ActiveCharacters;
            if (activeCharacters == null) return;

            //  опи€ списка Ч фикс ошибки Collection was modified
            var snapshot = new List<Character>(activeCharacters);

            bool hitAnyone = false;

            foreach (var character in snapshot)
            {
                if (character == null) continue;
                if (character.CharacterType == CharacterType.DefaultPlayer) continue;
                if (!character.LiveComponent.IsAlive) continue;

                Vector3 toEnemy = character.transform.position - attackerTransform.position;
                float distance = toEnemy.magnitude;

                if (distance > AttackRadius) continue;

                // »спользуем направление атаки (от джойстика или от движени€)
                float angle = Vector3.Angle(attackDirection, toEnemy);
                if (angle > AttackAngle) continue;

                character.LiveComponent.GetDamage(Damage);
                hitAnyone = true;
            }

            // јнимаци€ играет всегда при нажатии, урон Ч только если попали
            _animator?.SetTrigger("IsAttacking");
            _lockDamageTime = _lockDamageTimeMax;
        }

        public void OnUpdate()
        {
            if (_lockDamageTime > 0)
                _lockDamageTime -= Time.deltaTime;
        }
    }
}