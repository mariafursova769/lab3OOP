using DuelClub.Data;
using DuelClub.Entities;
using DuelClub.Repository.Base;

namespace DuelClub.Repository.Implementations
{
    public class DuelHistoryRepository : IDuelHistoryRepository
    {
        private readonly HogwartsDbContext _context;

        public DuelHistoryRepository(HogwartsDbContext context)
        {
            _context = context;
        }

        public void Add(DuelHistory history)
        {
            history.Id = _context.DuelHistories.Count + 1;
            _context.DuelHistories.Add(history);
        }

        public List<DuelHistory> GetAll()
        {
            return _context.DuelHistories;
        }
    }
}
