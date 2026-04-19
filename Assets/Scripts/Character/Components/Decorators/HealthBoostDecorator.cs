using UnityEngine;

namespace OmniumLessons
{
    // Пассивный скилл: увеличивает MaxHealth и восстанавливает здоровье на разницу.
    // Можно навешивать несколько раз (каждый уровень прокачки = новый декоратор).
    public class HealthBoostDecorator : ILiveComponentDecorator
    {
        private readonly int _extraMaxHealth;

        // override работает теперь, т.к. в базовом классе MaxHealth помечен как virtual
        public override int MaxHealth => _wrapped.MaxHealth + _extraMaxHealth;

        public HealthBoostDecorator(ILiveComponent wrapped, int bonusHealth = 25)
            : base(wrapped)
        {
            _extraMaxHealth = bonusHealth;
            // Сразу исцеляем на размер бонуса (как в Survivor.io — взял апгрейд, получил HP)
            // Отрицательный урон = хил в PlayerLiveComponent (Health -= damage, т.е. Health += bonusHealth)
            _wrapped.GetDamage(-bonusHealth);
        }

        public override void GetDamage(int damage)
        {
            // Здесь можно расширить логику в будущем:
            // - шанс заблокировать урон (эффект щита)
            // - отражение части урона обратно врагу
            // Сейчас просто пробрасываем дальше
            _wrapped.GetDamage(damage);
        }
    }
}
