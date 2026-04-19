using UnityEngine;

namespace OmniumLessons
{
    public class CharacterData : MonoBehaviour
    {
        [SerializeField] private int _scoreCost;
        [SerializeField] private float _defaultSpeed;
        [SerializeField] private Transform _characterTransform;
        [SerializeField] private CharacterController _characterController;

        [Header("Combat")]
        [SerializeField] public float AttackCooldown = 1f;
        [SerializeField] public int   AttackDamage   = 5;
        [SerializeField] public float AttackRadius   = 3f;
        [SerializeField] public float AttackAngle    = 60f;

        public float DefaultSpeed           => _defaultSpeed;
        public CharacterController CharacterController => _characterController;
        public Transform CharacterTransform => _characterTransform;
        public int ScoreCost                => _scoreCost;

        // Вызывается из UpgradeService при покупке апгрейда урона
        public void ApplyDamageBoost(int bonus)
        {
            AttackDamage += bonus;
        }

        // Вызывается из UpgradeService при покупке апгрейда радиуса
        public void ApplyRadiusBoost(float bonus)
        {
            AttackRadius += bonus;
        }
    }
}
