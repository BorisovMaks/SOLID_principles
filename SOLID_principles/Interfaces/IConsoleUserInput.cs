namespace SOLID_principles.Interfaces
{
    /// <summary>
    /// Принцип разделения интерфейсов (ISP). Интерфейс для пользовательского ввода
    /// Принцип инверсии зависимостей (DIP). Высокоуровневые классы (игра/настройка) зависят от абстракции ввода, а не от Console.
    /// </summary>
    public interface IConsoleUserInput
    {
        int GetNumberInput();
        int GetNumberInput(string text);
        string GetStringInput(string text);
    }
}