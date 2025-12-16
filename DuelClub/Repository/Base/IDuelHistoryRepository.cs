using DuelClub.Entities;

namespace DuelClub.Repository.Base
{
    public interface IDuelHistoryRepository
    {
        void Add(DuelHistory history);
        List<DuelHistory> GetAll();
    }
}
