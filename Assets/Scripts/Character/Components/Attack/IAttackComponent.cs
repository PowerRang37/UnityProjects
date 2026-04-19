namespace OmniumLessons
{
    public interface IAttackComponent
    {
        public int Damage { get; }

        public void Initialize(CharacterData characterData);

        // Возвращает true если удар прошёл (не на кулдауне)
        public bool TryMakeDamage(Character damageTarget);

        public void OnUpdate();
    }
}
