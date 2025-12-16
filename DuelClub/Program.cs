using System.Text;
using DuelClub.Data;
using DuelClub.Repository.Implementations;
using DuelClub.Service.Implementations;

Console.OutputEncoding = Encoding.UTF8;

var context = new HogwartsDbContext();

var wizardRepo = new WizardRepository(context);
var spellRepo = new SpellRepository(context);
var duelHistoryRepo = new DuelHistoryRepository(context);

var duelService = new DuelService(
    wizardRepo,
    spellRepo,
    duelHistoryRepo);

while (true)
{
    Console.WriteLine("\n=== 🧙 Дуельний клуб ===");
    Console.WriteLine("1 — Почати дуель");
    Console.WriteLine("2 — Переглянути історію дуелей");
    Console.WriteLine("0 — Вихід");
    Console.Write("Ваш вибір: ");

    var choice = Console.ReadLine();

    if (choice == "1")
    {
        var result = duelService.StartDuel(1, 2);
        Console.WriteLine("\n" + result.Log);
    }
    else if (choice == "2")
    {
        var history = duelService.GetDuelHistory();

        if (history.Count == 0)
        {
            Console.WriteLine("\nІсторія дуелей порожня.");
            continue;
        }

        Console.WriteLine("\n📜 Історія дуелей:");
        foreach (var duel in history)
        {
            Console.WriteLine($"\nДуель #{duel.Id}");
            Console.WriteLine($"Переможець: {duel.WinnerName}");
            Console.WriteLine($"Переможений: {duel.LoserName}");
            Console.WriteLine("Лог:");
            Console.WriteLine(duel.Log);
        }
    }
    else if (choice == "0")
    {
        break;
    }
    else
    {
        Console.WriteLine("❌ Невірний вибір.");
    }
}
