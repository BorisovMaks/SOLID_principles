namespace SOLID_principles.Interfaces
{
    /// <summary>
    /// Принцип разделения интерфейсов (ISP). Интерфейс настроек игры
    /// Принцип инверсии зависимостей (DIP). Игра зависит от IGameSettings, 
    /// поэтому источник/реализация хранения настроек может меняться.
    /// </summary>
    public interface IGameSettings
    {
        int MaxAttempts { get; set; }
        int MaxNumber { get; set; }
        int MinNumber { get; set; }
    }
}