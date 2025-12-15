using SOLID_principles.Domain;
using SOLID_principles.Interfaces;
using System.Text;

namespace SOLID_principles.Infrastructure.Settings
{
    /// <summary>
    /// Принцип единственной ответственности (SRP). Конфигурирование настроек (ввод, валидация, сохранение).
    /// Принцип инверсии зависимостей (DIP). Ввод/вывод для настройки без прямой зависимости от Console.
    /// </summary>
    public class ConfigurableSettingsProvider
    {
        private readonly IConsoleUserInput _userInput;
        private readonly IGameOutput _gameOutput;
        private GameSettings _settings;

        public ConfigurableSettingsProvider(IConsoleUserInput userInput, IGameOutput gameOutput)
        {
            _userInput = userInput;
            _gameOutput = gameOutput;
            _settings = new GameSettings();            
        }

        public IGameSettings GetSettings()
        {
            return _settings; 
        }

        public void ConfigureSettings()
        {
            _gameOutput.DisplayMessage("НАСТРОЙКА ИГРЫ");
            _gameOutput.DisplayMessage("\nНастройка диапазона чисел");

            _settings.MinNumber = GetValidNumber(
                "Введите минимальное число (по умолчанию 1): ",
                defaultValue: 1,
                minValue: int.MinValue,
                maxValue: int.MaxValue - 1);

            int minForMax = _settings.MinNumber + 1;
            int defaultMax = Math.Max(100, minForMax);

            _settings.MaxNumber = GetValidNumber(
                $"Введите максимальное число (должно быть >= {minForMax}, по умолчанию {defaultMax}): ",
                defaultValue: defaultMax,
                minValue: minForMax,
                maxValue: int.MaxValue);

            _settings.MaxAttempts = GetValidNumber(
                $"Введите количество попыток (от 1 до 20, по умолчанию 7): ",
                defaultValue: 7,
                minValue: 1,
                maxValue: 20);

            DisplayAllSettings();
        }

        private int GetValidNumber(string text, int defaultValue, int minValue = int.MinValue, int maxValue = int.MaxValue)
        {
            if(minValue > maxValue)
            {
                throw new ArgumentException("minValue не может быть больше maxValue");
            }

            while(true)
            {
                var input = _userInput.GetStringInput(text);
                if(string.IsNullOrEmpty(input))
                {
                    _gameOutput.DisplayMessage($"Используется значение по умолчанию: {defaultValue}");
                    return defaultValue;
                }

                if(!int.TryParse(input, out int number))
                {
                    _gameOutput.DisplayMessage("Некорректный ввод, введите целое число.");
                    continue;
                }

                if(number < minValue || number > maxValue)
                {
                    _gameOutput.DisplayMessage($"Введите число в диапазоне [от {minValue} до {maxValue}]");
                    continue;
                }

                return number;
            }
        }

        private void DisplayAllSettings()
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("\nНастройки успешно сохранены");
            builder.AppendLine($"Диапазон чисел: от {_settings.MinNumber} до {_settings.MaxNumber}");
            builder.AppendLine($"Количество попыток: {_settings.MaxAttempts}");
            var result = builder.ToString();
            _gameOutput.DisplayMessage(result);
        }
    }
}
