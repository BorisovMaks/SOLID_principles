using SOLID_principles.Domain;
using SOLID_principles.Interfaces;

namespace SOLID_principles.Infrastructure.Settings
{
    /// <summary>
    /// Принцип единственной ответственности (SRP). Предоставление дефолтных настроек
    /// Принцип открытости-закрытости (OCP). Реализует интерфейс ISettingsProvider, 
    /// поэтому можно добавлять другие провайдеры и подменять их без изменения игры 
    /// </summary>
    public class DefaultSettingsProvider : ISettingsProvider
    {
        public IGameSettings GetSettings()
        {
            return new GameSettings
            {
                MinNumber = 1,
                MaxNumber = 100,
                MaxAttempts = 9
            };
        }
    }
}
