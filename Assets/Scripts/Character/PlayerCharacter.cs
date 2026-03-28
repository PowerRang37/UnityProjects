using UnityEngine;
using System.Collections;

namespace OmniumLessons
{
    public class PlayerCharacter : Character
    {
        private Animator _animator;

        // Последнее направление движения — используем как fallback для атаки
        private Vector3 _lastMoveDirection = Vector3.forward;

        // Направление атаки (от второго джойстика или от движения)
        private Vector3 _attackDirection = Vector3.forward;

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

            LiveComponent = new PlayerLiveComponent(this);
            LiveComponent.OnCharacterDeath += OnDeath;

            AttackComponent = new CharacterAttackComponent();
            AttackComponent.Initialize(_characterData);
        }

        public override void Update()
        {
            if (!LiveComponent.IsAlive) return;

            // === ДВИЖЕНИЕ (левый джойстик / WASD) ===
            float moveHorizontal = Input.GetAxis("Horizontal");
            float moveVertical = Input.GetAxis("Vertical");
            Vector3 movementVector = new Vector3(moveHorizontal, 0.0f, moveVertical).normalized;

            MovableComponent.Move(movementVector);
            _animator?.SetFloat("Speed", movementVector.magnitude);

            if (movementVector != Vector3.zero)
            {
                _lastMoveDirection = movementVector;
                MovableComponent.Rotation(movementVector);
            }

            // === ВТОРОЙ ДЖОЙСТИК (правый стик / стрелки) ===
            float attackHorizontal = Input.GetAxis("RightStickHorizontal");
            float attackVertical = Input.GetAxis("RightStickVertical");
            Vector3 rightStick = new Vector3(attackHorizontal, 0f, attackVertical);

            if (rightStick.magnitude > 0.3f)
            {
                // Есть ввод второго джойстика — поворачиваем и атакуем в его направлении
                _attackDirection = rightStick.normalized;
                MovableComponent.Rotation(_attackDirection);
                (AttackComponent as CharacterAttackComponent)?.MakeDamageArea(transform, _attackDirection);
            }

            // === АТАКА КНОПКОЙ (Space / кнопка на мобилке) ===
            if (Input.GetButtonDown("Jump"))
            {
                // Атакуем в направлении куда смотрим
                // Если двигались — в направлении движения, иначе — в последнее направление
                _attackDirection = movementVector != Vector3.zero ? movementVector : _lastMoveDirection;
                (AttackComponent as CharacterAttackComponent)?.MakeDamageArea(transform, _attackDirection);
            }

            AttackComponent.OnUpdate();
        }

        private void OnDeath(Character character)
        {
            if (_animator != null)
                _animator.SetBool("IsDead", true);

            Debug.Log("=== PLAYER DEATH ANIMATION STARTED ===");
            StartCoroutine(DeathSequence());
        }

        private IEnumerator DeathSequence()
        {
            yield return new WaitForSeconds(3.5f);

            if (_animator != null)
                _animator.SetBool("IsDead", false);

            Debug.Log("Player death sequence finished");
        }
    }
}