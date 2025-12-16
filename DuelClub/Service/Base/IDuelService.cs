using DuelClub.Service.Views;

namespace DuelClub.Service.Base
{
    public interface IDuelService
    {
        DuelResultView StartDuel(int wizard1Id, int wizard2Id);
        List<DuelHistoryView> GetDuelHistory();
    }
}

