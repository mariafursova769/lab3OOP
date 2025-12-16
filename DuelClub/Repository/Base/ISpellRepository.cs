using DuelClub.Entities;

namespace DuelClub.Repository.Base
{
    public interface ISpellRepository
    {
        SpellEntity GetByWizardId(int wizardId);
    }
}
