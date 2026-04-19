using System;

namespace OmniumLessons
{
    public interface ILiveComponent
    {
        // Смерть персонажа — передаёт ссылку на погибшего
        public event Action<Character> OnCharacterDeath;

        // Изменение HP — передаёт (currentHealth, maxHealth)
        // Подписчики (HealthBar и др.) реагируют на изменение, а не опрашивают каждый кадр
        public event Action<float, int> OnHealthChanged;

        public bool  IsAlive    { get; }
        public int   MaxHealth  { get; }
        public float Health     { get; }

        public void GetDamage(int damage);
    }
}
