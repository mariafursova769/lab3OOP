using DuelClub.Entities;

namespace DuelClub.Data
{
    public class HogwartsDbContext
    {
        public List<WizardEntity> Wizards { get; set; }
        public List<SpellEntity> Spells { get; set; }
        public List<WizardSpell> WizardSpells { get; set; }
        public List<DuelHistory> DuelHistories { get; set; }

        public HogwartsDbContext()
        {
            Wizards = new List<WizardEntity>();
            Spells = new List<SpellEntity>();
            WizardSpells = new List<WizardSpell>();
            DuelHistories = new List<DuelHistory>();

            SeedData();
        }

        private void SeedData()
        {
            Wizards.Add(new WizardEntity { Id = 1, Name = "Гаррі Поттер", Power = 80 });
            Wizards.Add(new WizardEntity { Id = 2, Name = "Драко Мелфой", Power = 70 });

            Spells.Add(new SpellEntity { Id = 1, Name = "Ступефай", Damage = 20 });
            Spells.Add(new SpellEntity { Id = 2, Name = "Петрифікус Тоталус", Damage = 25 });

            WizardSpells.Add(new WizardSpell { Id = 1, WizardId = 1, SpellId = 1 });
            WizardSpells.Add(new WizardSpell { Id = 2, WizardId = 2, SpellId = 2 });
        }
    }
}
