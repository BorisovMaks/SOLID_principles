using SOLID_principles.Domain;
using SOLID_principles.Infrastructure;
using SOLID_principles.Infrastructure.Settings;
using SOLID_principles.Interfaces;

namespace SOLID_principles;

internal class Program
{
    /// <summary>
    /// Принцип единственной ответственности (SRP). Точка входа, которая собирает зависимости и запускает сценарий
    /// Принцип Инверсии зависимостей (DIP). Зависимости создаются в одном месте и передаются в игру снаружи, вместо создания внутри игры
    /// </summary>
    /// <param name="args"></param>
    static void Main(string[] args)
    {
        Console.WriteLine("Игра 'Угадай число'\n");

        IConsoleUserInput userInput = new ConsoleUserInput();
        IGameOutput output = new ConsoleGameOutput();

        var settingsProvider = new ConfigurableSettingsProvider(userInput, output);
        settingsProvider.ConfigureSettings();

        var settings = settingsProvider.GetSettings();

        IRandomNumberGenerator randomNumberGenerator = new RandomNumberGenerator();

        GuessTheNumberGameBase game = GameModeSelector.SelectGame(
            settings,
            randomNumberGenerator,
            userInput,
            output);

        output.DisplayMessage("\nИгра начинается! Погнали!");

        game.StartGame();

        output.DisplayMessage("\nДля выхода нажмите любую клавишу..");
        Console.ReadKey();
    }
}
