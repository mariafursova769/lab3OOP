using DuelClub.Entities;
using DuelClub.Repository.Base;
using DuelClub.Service.Base;
using DuelClub.Service.Views;
using System.Text;
using DuelClub.Service.Mappers;


namespace DuelClub.Service.Implementations
{
    public class DuelService : IDuelService
    {
        private readonly IWizardRepository _wizardRepository;
        private readonly ISpellRepository _spellRepository;
        private readonly IDuelHistoryRepository _duelHistoryRepository;

        public DuelService(
            IWizardRepository wizardRepository,
            ISpellRepository spellRepository,
            IDuelHistoryRepository duelHistoryRepository)
        {
            _wizardRepository = wizardRepository;
            _spellRepository = spellRepository;
            _duelHistoryRepository = duelHistoryRepository;
        }

        public DuelResultView StartDuel(int wizard1Id, int wizard2Id)
        {
            var wizard1 = _wizardRepository.GetById(wizard1Id);
            var wizard2 = _wizardRepository.GetById(wizard2Id);

            int power1 = wizard1.Power;
            int power2 = wizard2.Power;

            var spell1 = _spellRepository.GetByWizardId(wizard1Id);
            var spell2 = _spellRepository.GetByWizardId(wizard2Id);

            var log = new StringBuilder();
            log.AppendLine($"⚔️ Початок дуелі: {wizard1.Name} проти {wizard2.Name}");

            bool turn = true;

            while (power1 > 0 && power2 > 0)
            {
                if (turn)
                {
                    power2 -= spell1.Damage;
                    log.AppendLine($"{wizard1.Name} використовує «{spell1.Name}» (−{spell1.Damage})");
                }
                else
                {
                    power1 -= spell2.Damage;
                    log.AppendLine($"{wizard2.Name} використовує «{spell2.Name}» (−{spell2.Damage})");
                }

                turn = !turn;
            }

            var winner = power1 > 0 ? wizard1 : wizard2;
            var loser = power1 > 0 ? wizard2 : wizard1;

            log.AppendLine($"🏆 Переможець: {winner.Name}");

            _duelHistoryRepository.Add(new DuelHistory
            {
                WinnerId = winner.Id,
                LoserId = loser.Id,
                TurnLog = log.ToString()
            });

            return new DuelResultView
            {
                WinnerName = winner.Name,
                LoserName = loser.Name,
                Log = log.ToString()
            };
        }
        public List<DuelHistoryView> GetDuelHistory()
        {
            var histories = _duelHistoryRepository.GetAll();
            var result = new List<DuelHistoryView>();

            foreach (var history in histories)
            {
                var winner = _wizardRepository.GetById(history.WinnerId);
                var loser = _wizardRepository.GetById(history.LoserId);

                result.Add(
                    DuelHistoryMapper.ToView(
                        history,
                        winner.Name,
                        loser.Name));
            }

            return result;
        }

    }
}
