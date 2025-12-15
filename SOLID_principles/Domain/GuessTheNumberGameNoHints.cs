using SOLID_principles.Interfaces;

namespace SOLID_principles.Domain
{
    /// <summary>
    /// Принцип подстановки Барбары Лисков (LSP). Сохраняет контракт базовой игры;
    /// игра без подсказок, правила игры не меняются.
    /// </summary>
    public sealed class GuessTheNumberGameNoHints : GuessTheNumberGameBase
    {
        public GuessTheNumberGameNoHints(
            IGameSettings settings,
            IRandomNumberGenerator randomNumberGenerator,
            IConsoleUserInput userInput,
            IGameOutput output) 
            : base(settings, randomNumberGenerator, userInput, output)
        {
        }

        protected override void OnWrongGuess(int guess, int targetNumber)
        {
        }
    }
}
