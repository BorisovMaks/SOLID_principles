namespace SOLID_principles.Interfaces
{
    /// <summary>
    /// Принцип инверсии зависимости (DIP). Получение настроек вынесено в абстракцию,
    /// чтобы игра не зависела от способа их получения.
    /// </summary>
    public interface ISettingsProvider
    {
        IGameSettings GetSettings();
    }
}