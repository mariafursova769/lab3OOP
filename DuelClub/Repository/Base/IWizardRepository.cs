using DuelClub.Entities;

namespace DuelClub.Repository.Base
{
    public interface IWizardRepository
    {
        List<WizardEntity> GetAll();
        WizardEntity GetById(int id);
        void Add(WizardEntity wizard);
        void Update(WizardEntity wizard);
        void Delete(int id);
    }
}
