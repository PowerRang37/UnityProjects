using UnityEngine;

namespace OmniumLessons
{
    // Пассивный скилл: снижает весь входящий урон на процент.
    public class DamageReductionDecorator : ILiveComponentDecorator
    {
        private readonly float _reductionPercent; // 0.0 – 1.0

        public DamageReductionDecorator(ILiveComponent wrapped, float reductionPercent = 0.2f)
            : base(wrapped)
        {
            _reductionPercent = Mathf.Clamp01(reductionPercent);
        }

        public override void GetDamage(int damage)
        {
            int reduced = Mathf.RoundToInt(damage * (1f - _reductionPercent));
            _wrapped.GetDamage(reduced);
        }
    }
}
