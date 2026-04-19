using UnityEngine;

namespace OmniumLessons
{
    // Вешается на дочерний объект с Animator (MC_Animations_new(2) и Enemy_1)
    // Получает Animation Events и передаёт в Character скрипт на родителе
    public class AnimationEventReceiver : MonoBehaviour
    {
        private PlayerCharacter _playerCharacter;
        private EnemyCharacter _enemyCharacter;

        private void Awake()
        {
            _playerCharacter = GetComponentInParent<PlayerCharacter>();
            _enemyCharacter = GetComponentInParent<EnemyCharacter>();
        }

        // Вызывается из Animation Event
        public void OnAttackHit()
        {
            _playerCharacter?.OnAttackHit();
            _enemyCharacter?.OnAttackHit();
        }
    }
}
