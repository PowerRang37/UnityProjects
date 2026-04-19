using UnityEngine;
using System.Collections;

namespace OmniumLessons
{
    public class EnemyCharacter : Character
    {
        [SerializeField] private AiState _aiState;
        [SerializeField] private int _maxHealth = 100;
        [SerializeField] private float _rotationSpeed = 4f;

        private Animator _animator;
        private bool _isDying = false;
        private bool _isAttacking = false;

        public override Character CharacterTarget => GameManager.Instance.CharacterFactory.Player;

        public override void Initialize()
        {
            if (_characterData == null)
                _characterData = GetComponent<CharacterData>();

            base.Initialize();

            _animator = GetComponentInChildren<Animator>();

            LiveComponent = new EnemyLiveComponent(this, _maxHealth);
            LiveComponent.OnCharacterDeath += OnDeath;

            AttackComponent = new CharacterAttackComponent();
            AttackComponent.Initialize(_characterData);

            _aiState = AiState.MoveToTarget;
            _isDying = false;
            _isAttacking = false;
        }

        public override void Update()
        {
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
            Vector3 direction = CharacterTarget.transform.position - _characterData.CharacterTransform.position;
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
            // Медленный поворот к игроку — можно обойти сзади
            Vector3 dirToPlayer = CharacterTarget.transform.position - transform.position;
            dirToPlayer.y = 0;
            if (dirToPlayer != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(dirToPlayer.normalized);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    _rotationSpeed * Time.deltaTime);
            }

            if (_isAttacking) return;

            if (Vector3.Distance(CharacterTarget.transform.position,
                    _characterData.CharacterController.transform.position) > 1.8f)
            {
                _aiState = AiState.MoveToTarget;
                return;
            }

            StartCoroutine(AttackSequence());
        }

        private IEnumerator AttackSequence()
        {
            _isAttacking = true;

            // Запускаем анимацию — урон придёт через Animation Event OnAttackHit()
            _animator?.SetTrigger("IsAttacking");

            // Ждём кулдаун перед следующей атакой
            yield return new WaitForSeconds(_characterData.AttackCooldown);
            _isAttacking = false;
        }

        // Вызывается через AnimationEventReceiver из Animation Event
        public void OnAttackHit()
        {
            if (!LiveComponent.IsAlive || CharacterTarget == null) return;

            float dist = Vector3.Distance(
                CharacterTarget.transform.position,
                _characterData.CharacterController.transform.position);

            if (dist <= 1.8f)
            {
                Vector3 toPlayer = (CharacterTarget.transform.position - transform.position).normalized;
                float angle = Vector3.Angle(transform.forward, toPlayer);

                if (angle <= 90f)
                    CharacterTarget.LiveComponent.GetDamage(_characterData.AttackDamage);
            }
        }

        private void OnDeath(Character character)
        {
            if (_isDying) return;
            _isDying = true;

            _aiState = AiState.None;
            StopAllCoroutines();
            _isAttacking = false;

            _animator?.SetFloat("Speed", 0f);
            _animator?.ResetTrigger("IsHit");
            _animator?.ResetTrigger("IsAttacking");
            _animator?.SetBool("IsDead", true);

            StartCoroutine(DeathCleanup());
        }

        private IEnumerator DeathCleanup()
        {
            yield return new WaitForSeconds(10f);
            gameObject.SetActive(false);
        }
    }
}
