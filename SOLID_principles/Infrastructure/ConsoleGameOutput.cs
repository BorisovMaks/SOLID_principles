using SOLID_principles.Interfaces;

namespace SOLID_principles.Infrastructure
{
    /// <summary>
    /// Принцип единственной ответственности (SRP).
    /// Вывод на консоль и форматирование сообщений
    /// </summary>
    public class ConsoleGameOutput : IGameOutput
    {
        public void DisplayMessage(string message)
        {
            Console.WriteLine(message);
        }

        public void DisplayHint(string hint)
        {
            Console.WriteLine(hint);
        }

        public void DisplayGameResult(bool isWin, int targetNumber, int attemptUsed)
        {
            if (isWin)
            {
                Console.WriteLine($"\nПоздравляем! Вы угадали число {targetNumber} за {attemptUsed} попыток!");
            }
            else
            {
                Console.WriteLine($"\nВам не повезло, игра окончена. Загаданное число было: {targetNumber}");
            }
        }
    }
}
