using DuelClub.Entities;
using DuelClub.Service.Views;

namespace DuelClub.Service.Mappers
{
    public static class DuelHistoryMapper
    {
        public static DuelHistoryView ToView(
            DuelHistory history,
            string winnerName,
            string loserName)
        {
            return new DuelHistoryView
            {
                Id = history.Id,
                WinnerName = winnerName,
                LoserName = loserName,
                Log = history.TurnLog
            };
        }
    }
}
