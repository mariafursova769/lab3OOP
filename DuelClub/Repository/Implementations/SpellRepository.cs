using DuelClub.Data;
using DuelClub.Entities;
using DuelClub.Repository.Base;

namespace DuelClub.Repository.Implementations
{
    public class SpellRepository : ISpellRepository
    {
        private readonly HogwartsDbContext _context;

        public SpellRepository(HogwartsDbContext context)
        {
            _context = context;
        }

        public SpellEntity GetByWizardId(int wizardId)
        {
            var spellId = _context.WizardSpells
                .First(ws => ws.WizardId == wizardId)
                .SpellId;

            return _context.Spells.First(s => s.Id == spellId);
        }
    }
}
