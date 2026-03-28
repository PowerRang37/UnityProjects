using UnityEngine;

namespace OmniumLessons
{
    public class CharacterMovementComponent : IMovable
    {
        private CharacterData characterData;
        private float _speed;

        public float Speed
        {
            get => _speed;
            set
            {
                if (value < 0) value = 0;
                _speed = value;
            }
        }

        public void Initialize(CharacterData characterData)
        {
            this.characterData = characterData;
            _speed = characterData.DefaultSpeed;
        }

        public void Move(Vector3 direction)
        {
            if (direction == Vector3.zero)
                return;

            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            Vector3 move = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;

            characterData.CharacterController.Move(move * Speed * Time.deltaTime);
        }

        // === УЛУЧШЕННЫЙ ПОВОРОТ: быстрый, но не телепорт ===
        public void Rotation(Vector3 direction)
        {
            if (direction == Vector3.zero)
                return;

            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;

            // Разница УЖЕ по кратчайшему пути (-180 ... 180)
            float delta = Mathf.DeltaAngle(
                characterData.CharacterTransform.eulerAngles.y,
                targetAngle
            );

            float rotateSpeed = 400f; // скорость градусов в секунду

            float newAngle =
                characterData.CharacterTransform.eulerAngles.y +
                delta * Time.deltaTime * (rotateSpeed / 180f);

            characterData.CharacterTransform.rotation =
                Quaternion.Euler(0, newAngle, 0);
        }
    }
}