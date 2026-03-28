using UnityEngine;

namespace OmniumLessons
{
    public class EnemyCharacter : Character
    {
        [SerializeField] private AiState _aiState;

        private Animator _animator;

        public override Character CharacterTarget => GameManager.Instance.CharacterFactory.Player;

        public override void Initialize()
        {
            if (_characterData == null)
                _characterData = GetComponent<CharacterData>();

            base.Initialize();

            // Получаем Animator с дочернего объекта (3D модели)
            _animator = GetComponentInChildren<Animator>();

            LiveComponent = new EnemyLiveComponent(this);
            // Подписываемся на смерть
            LiveComponent.OnCharacterDeath += OnDeath;

            AttackComponent = new CharacterAttackComponent();
            AttackComponent.Initialize(_characterData);
        }

        public override void Update()
        {
            // Если враг мёртв — ничего не делаем
            if (!LiveComponent.IsAlive)
                return;

            AttackComponent?.OnUpdate();

            switch (_aiState)
            {
                case AiState.None:
                    return;
                case AiState.MoveToTarget:
                    Move();
                    return;
                case AiState.Attack:
                    Attack();
                    return;
            }
        }

        private void Move()
        {
            Vector3 direction = CharacterTarget.transform.position - _characterData.CharacterTransform.transform.position;
            direction.Normalize();
            MovableComponent.Move(direction);
            MovableComponent.Rotation(direction);
            _animator?.SetFloat("Speed", 1f);

            if (Vector3.Distance(CharacterTarget.transform.position,
                    _characterData.CharacterController.transform.position) <= 1.8f)
            {
                _aiState = AiState.Attack;
                _animator?.SetFloat("Speed", 0f);
            }
        }

        private void Attack()
        {
            AttackComponent.MakeDamage(CharacterTarget);

            if (Vector3.Distance(CharacterTarget.transform.position,
                    _characterData.CharacterController.transform.position) > 1.8f)
            {
                _aiState = AiState.MoveToTarget;
            }
        }

        private void OnDeath(Character character)
        {
            _animator?.SetBool("IsDead", true);
        }
    }
}
