using DuelClub.Entities;
using DuelClub.Service.Views;

namespace DuelClub.Service.Mappers
{
    public static class WizardMapper
    {
        public static WizardView ToView(WizardEntity entity)
        {
            return new WizardView
            {
                Id = entity.Id,
                Name = entity.Name,
                Power = entity.Power
            };
        }
    }
}
