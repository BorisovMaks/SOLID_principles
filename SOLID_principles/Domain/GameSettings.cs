using SOLID_principles.Interfaces;

namespace SOLID_principles.Domain
{
    /// <summary>
    /// Принцип единственной ответственности (SRP). Настройки игры, без логики игрового процесса
    public class GameSettings : IGameSettings
    {
        public int MinNumber { get; set; }
        public int MaxNumber { get; set; }
        public int MaxAttempts { get; set; }
    }
}
