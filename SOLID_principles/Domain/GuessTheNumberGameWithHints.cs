using SOLID_principles.Interfaces;

namespace SOLID_principles.Domain
{
    /// <summary>
    /// Принцип подстановки Барбары Лисков (LSP). Сохраняет контракт базовой игры
    /// и добавляет подсказки, не меняя правила игрового процесса.
    /// </summary>
    public sealed class GuessTheNumberGameWithHints : GuessTheNumberGameBase
    {
        private readonly IGameOutput _output;
        public GuessTheNumberGameWithHints(
            IGameSettings settings,
            IRandomNumberGenerator randomNumberGenerator,
            IConsoleUserInput userInput,
            IGameOutput output)
            : base(settings, randomNumberGenerator, userInput, output)
        {
            _output = output;
        }

        protected override void OnWrongGuess(int guess, int targetNumber)
        {
            var hint = guess < targetNumber ? $"\nЗагаданное число БОЛЬШЕ {guess}" : $"\nЗагаданное число МЕНЬШЕ {guess}";
            _output.DisplayHint(hint);
        }
    }
}
