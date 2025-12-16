using DuelClub.Data;
using DuelClub.Entities;
using DuelClub.Repository.Base;

namespace DuelClub.Repository.Implementations
{
    public class WizardRepository : IWizardRepository
    {
        private readonly HogwartsDbContext _context;

        public WizardRepository(HogwartsDbContext context)
        {
            _context = context;
        }

        public List<WizardEntity> GetAll()
        {
            return _context.Wizards;
        }

        public WizardEntity GetById(int id)
        {
            return _context.Wizards.FirstOrDefault(w => w.Id == id);
        }

        public void Add(WizardEntity wizard)
        {
            _context.Wizards.Add(wizard);
        }

        public void Update(WizardEntity wizard)
        {
            var existing = GetById(wizard.Id);
            if (existing != null)
            {
                existing.Name = wizard.Name;
                existing.Power = wizard.Power;
            }
        }

        public void Delete(int id)
        {
            var wizard = GetById(id);
            if (wizard != null)
                _context.Wizards.Remove(wizard);
        }
    }
}
