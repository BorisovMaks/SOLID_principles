namespace SOLID_principles.Interfaces
{
    /// <summary>
    /// Принцип разделения интерфейсов (ISP). Интерфейс для пользовательского вывода (подсказки/сообщения/результат).
    /// Принцип инверсии зависимостей (DIP). Игра зависит от абстракций ввода и не знает, куда именно выводятся сообщения.
    /// </summary>
    public interface IGameOutput
    {
        void DisplayHint(string hint);
        void DisplayMessage(string message);
        void DisplayGameResult(bool isWin, int targetNumber, int attemptUsed);
    }
}