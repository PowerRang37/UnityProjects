namespace OmniumLessons
{
    // Базовый декоратор — просто пробрасывает все вызовы в обёрнутый компонент.
    // Конкретные скиллы наследуются от этого класса и переопределяют нужные методы.
    public abstract class ILiveComponentDecorator : ILiveComponent
    {
        protected readonly ILiveComponent _wrapped;

        public event System.Action<Character> OnCharacterDeath
        {
            add    => _wrapped.OnCharacterDeath += value;
            remove => _wrapped.OnCharacterDeath -= value;
        }

        // Пробрасываем новое событие изменения HP — HealthBar подписан именно на него
        public event System.Action<float, int> OnHealthChanged
        {
            add    => _wrapped.OnHealthChanged += value;
            remove => _wrapped.OnHealthChanged -= value;
        }

        // virtual — чтобы наследники могли переопределить (например HealthBoostDecorator меняет MaxHealth)
        public virtual bool  IsAlive    => _wrapped.IsAlive;
        public virtual int   MaxHealth  => _wrapped.MaxHealth;
        public virtual float Health     => _wrapped.Health;

        protected ILiveComponentDecorator(ILiveComponent wrapped)
        {
            _wrapped = wrapped;
        }

        public virtual void GetDamage(int damage)
        {
            _wrapped.GetDamage(damage);
        }
    }
}
