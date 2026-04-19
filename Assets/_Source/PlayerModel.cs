using System;
using R3;

namespace _Source
{
    public class PlayerModel
    {
        public int MaxHp { get; }
        public int MaxMana { get; }
        public float LowHp { get; }
        public int SpellMana { get; }

        public ReactiveProperty<int> CurrentHp { get; }
        public ReactiveProperty<int> CurrentMana { get; }
        public ReactiveProperty<int> Coins { get; }
        public ReactiveProperty<int> Medkits { get; }
        public ReactiveProperty<bool> IsSpell { get; } = new(false);

        public PlayerModel(int maxHp, int maxMana, float lowHp, int spellMana)
        {
            MaxHp = maxHp;
            MaxMana = maxMana;
            LowHp = lowHp;
            SpellMana = spellMana;

            CurrentHp = new ReactiveProperty<int>(maxHp);
            CurrentMana = new ReactiveProperty<int>(maxMana);
            Coins = new ReactiveProperty<int>(0);
            Medkits = new ReactiveProperty<int>(3);
        }

        public void Heal(int sum)
        {
            if (Medkits.Value > 0 && CurrentHp.Value < MaxHp)
            {
                Medkits.Value--;
                CurrentHp.Value = Math.Min(CurrentHp.Value + sum, MaxHp);
            }
        }

        public void Spell()
        {
            if (CurrentMana.Value >= SpellMana && !IsSpell.Value)
            {
                CurrentMana.Value -= SpellMana;
            }
        }
    }
}