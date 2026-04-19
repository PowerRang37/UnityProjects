using UnityEngine;
using System.Collections;

namespace OmniumLessons
{
    public class PlayerCharacter : Character
    {
        private Animator _animator;

        [SerializeField] private int _maxHealth = 50;

        private Vector3 _attackDirection = Vector3.forward;
        private bool _isAttacking = false;
        private Camera _mainCamera;

        public override Character CharacterTarget
        {
            get
            {
                Character target = null;
                float nearest = float.MaxValue;
                var activePool = GameManager.Instance.CharacterFactory.ActiveCharacters;

                foreach (var activeCharacter in activePool)
                {
                    if (activeCharacter.CharacterType == CharacterType.DefaultPlayer) continue;
                    if (!activeCharacter.LiveComponent.IsAlive) continue;

                    float distance = Vector3.Distance(activeCharacter.transform.position, transform.position);
                    if (distance < nearest && distance <= 20f)
                    {
                        nearest = distance;
                        target = activeCharacter;
                    }
                }
                return target;
            }
        }

        public override void Initialize()
        {
            if (_characterData == null)
                _characterData = GetComponent<CharacterData>();

            base.Initialize();

            _animator = GetComponentInChildren<Animator>();
            _mainCamera = Camera.main;

            LiveComponent = new PlayerLiveComponent(this, _maxHealth);
            LiveComponent.OnCharacterDeath += OnDeath;

            AttackComponent = new CharacterAttackComponent();
            AttackComponent.Initialize(_characterData);
        }

        public override void Update()
        {
            if (!LiveComponent.IsAlive) return;

            HandleMovement();
            HandleAttack();
            AttackComponent.OnUpdate();
        }

        private void HandleMovement()
        {
            float moveHorizontal = Input.GetAxis("Horizontal");
            float moveVertical = Input.GetAxis("Vertical");
            Vector3 movementVector = new Vector3(moveHorizontal, 0.0f, moveVertical).normalized;

            MovableComponent.Move(movementVector);
            _animator?.SetFloat("Speed", movementVector.magnitude * 0.6f);

            if (_isAttacking) return;

            if (movementVector.magnitude > 0.1f)
            {
                // Двигаемся — смотрим по WASD
                _attackDirection = movementVector;
                MovableComponent.Rotation(movementVector);
            }
            else
            {
                // Стоим — смотрим на мышь
                Vector3 mouseDir = GetMouseDirection();
                if (mouseDir != Vector3.zero)
                {
                    _attackDirection = mouseDir;
                    MovableComponent.Rotation(mouseDir);
                }

                // Правый стик геймпада перебивает мышь
                float attackH = Input.GetAxis("RightStickHorizontal");
                float attackV = Input.GetAxis("RightStickVertical");
                Vector3 rightStick = new Vector3(attackH, 0f, attackV);
                if (rightStick.magnitude > 0.3f)
                {
                    _attackDirection = rightStick.normalized;
                    MovableComponent.Rotation(_attackDirection);
                }
            }
        }

        private Vector3 GetMouseDirection()
        {
            if (_mainCamera == null) return Vector3.zero;

            Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);
            Plane groundPlane = new Plane(Vector3.up, transform.position);

            if (groundPlane.Raycast(ray, out float distance))
            {
                Vector3 mouseWorldPos = ray.GetPoint(distance);
                Vector3 dir = mouseWorldPos - transform.position;
                dir.y = 0;
                if (dir.magnitude > 0.5f)
                    return dir.normalized;
            }
            return Vector3.zero;
        }

        private void HandleAttack()
        {
            if (_isAttacking) return;

            float attackH = Input.GetAxis("RightStickHorizontal");
            float attackV = Input.GetAxis("RightStickVertical");
            if (new Vector3(attackH, 0f, attackV).magnitude > 0.3f)
            {
                StartCoroutine(AttackSequence(_attackDirection));
                return;
            }

            if (Input.GetMouseButtonDown(0) || Input.GetButtonDown("Jump"))
                StartCoroutine(AttackSequence(_attackDirection));
        }

        private IEnumerator AttackSequence(Vector3 direction)
        {
            _isAttacking = true;
            MovableComponent.Rotation(direction);
            _animator?.SetTrigger("IsAttacking");

            // Урон через Animation Event — OnAttackHit()
            yield return new WaitForSeconds(_characterData.AttackCooldown);
            _isAttacking = false;
        }

        // Вызывается через AnimationEventReceiver из Animation Event
        public void OnAttackHit()
        {
            if (!LiveComponent.IsAlive) return;
            (AttackComponent as CharacterAttackComponent)?.MakeDamageArea(transform, _attackDirection);
        }

        private void OnDeath(Character character)
        {
            if (_animator != null)
                _animator.SetBool("IsDead", true);

            StopAllCoroutines();
            _isAttacking = false;
            StartCoroutine(DeathSequence());
        }

        private IEnumerator DeathSequence()
        {
            yield return new WaitForSeconds(3.5f);
            if (_animator != null)
                _animator.SetBool("IsDead", false);
        }
        // Вызывается из меню апгрейдов или при подборе предмета
        public void ApplySkill_HealthBoost(int bonusHp = 25)
        {
            LiveComponent = new HealthBoostDecorator(LiveComponent, bonusHp);
        }

        public void ApplySkill_Armor(float reduction = 0.2f)
        {
            LiveComponent = new DamageReductionDecorator(LiveComponent, reduction);
        }
    }
}
