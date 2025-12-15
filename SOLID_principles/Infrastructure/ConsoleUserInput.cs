using SOLID_principles.Interfaces;

namespace SOLID_principles.Infrastructure
{
    /// <summary>
    /// Принцип единственной ответственности (SRP).
    /// Чтение данных из консоли и преобразование их к нужному типу.
    /// </summary>
    public class ConsoleUserInput : IConsoleUserInput
    {
        public int GetNumberInput()
        {
            return GetNumberInput("Введите число");
        }

        public int GetNumberInput(string text)
        {
            Console.Write(text + " ");
            int number;
            while (!int.TryParse(Console.ReadLine(), out number))
            {
                Console.WriteLine("Пожалуйста, введите целое число");
            }
            return number;
        }

        public string GetStringInput(string text)
        {
            Console.Write(text);
            return Console.ReadLine()?.Trim() ?? string.Empty;
        }
    }
}
