using SOLID_principles.Domain;
using SOLID_principles.Interfaces;
using System.Text;

namespace SOLID_principles
{
    /// <summary>
    /// Принцип единственной ответственности (SRP). Выбор режима и сборка конкретной реализации.
    /// </summary>
    public static class GameModeSelector
    {
        public static GuessTheNumberGameBase SelectGame(
            IGameSettings settings,
            IRandomNumberGenerator randomNumberGenerator,
            IConsoleUserInput userInput,
            IGameOutput output)
        {
            while (true)
            {
                StringBuilder builder = new StringBuilder();
                builder.AppendLine("Выберите режим игры:");
                builder.AppendLine(" 1 - С подсказками");
                builder.AppendLine(" 2 - Без подсказок");
                builder.Append("Введите 1 или 2: ");
                var result = builder.ToString();
                output.DisplayMessage(result);

                var choice = userInput.GetStringInput(string.Empty);

                switch (choice)
                {
                    case "1":
                        return new GuessTheNumberGameWithHints(settings, randomNumberGenerator, userInput, output);
                    case "2":
                        return new GuessTheNumberGameNoHints(settings, randomNumberGenerator, userInput, output);
                    default:
                        output.DisplayMessage("Некорректный выбор. Введите 1 или 2");
                        break;
                }
            }
        }
    }
}
