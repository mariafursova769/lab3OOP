using DuelClub.Repository.Base;
using DuelClub.Service.Base;
using DuelClub.Service.Mappers;
using DuelClub.Service.Views;

namespace DuelClub.Service.Implementations
{
    public class WizardService : IWizardService
    {
        private readonly IWizardRepository _wizardRepository;

        public WizardService(IWizardRepository wizardRepository)
        {
            _wizardRepository = wizardRepository;
        }

        public List<WizardView> GetAllWizards()
        {
            return _wizardRepository
                .GetAll()
                .Select(WizardMapper.ToView)
                .ToList();
        }
    }
}
