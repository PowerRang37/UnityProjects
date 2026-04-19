using UnityEngine;

namespace OmniumLessons
{
    public class CharacterAttackComponent : IAttackComponent
    {
        private float _lockDamageTimeMax => _characterData.AttackCooldown;
        private float _lockDamageTime = 0;
        private CharacterData _characterData;

        public int Damage => _characterData.AttackDamage;

        public void Initialize(CharacterData characterData)
        {
            _characterData = characterData;
        }

        public bool TryMakeDamage(Character damageTarget)
        {
            if (_lockDamageTime > 0) return false;
            if (damageTarget == null || damageTarget.LiveComponent == null) return false;
            if (!damageTarget.LiveComponent.IsAlive) return false;

            damageTarget.LiveComponent.GetDamage(Damage);
            _lockDamageTime = _lockDamageTimeMax;
            return true;
        }

        public void MakeDamageArea(Transform attackerTransform, Vector3 direction)
        {
            var snapshot = new System.Collections.Generic.List<Character>(
                GameManager.Instance.CharacterFactory.ActiveCharacters);

            foreach (var target in snapshot)
            {
                if (target.CharacterType == CharacterType.DefaultPlayer) continue;
                if (!target.LiveComponent.IsAlive) continue;

                Vector3 toTarget = target.transform.position - attackerTransform.position;
                float distance = toTarget.magnitude;
                if (distance > _characterData.AttackRadius) continue;

                float angle = Vector3.Angle(direction, toTarget);
                if (angle > _characterData.AttackAngle) continue;

                target.LiveComponent.GetDamage(Damage);
            }

            _lockDamageTime = _lockDamageTimeMax;
        }

        public void OnUpdate()
        {
            if (_lockDamageTime > 0)
                _lockDamageTime -= Time.deltaTime;
        }
    }
}
