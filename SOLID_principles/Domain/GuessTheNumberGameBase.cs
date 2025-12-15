using SOLID_principles.Interfaces;

namespace SOLID_principles.Domain
{
    /// <summary>
    /// Принцип подстановки Барбары Лисков (LSP). Задает контракт игрового цикла;
    /// наследники могут менять только шаг подсказки, не меняя правил окончания игры и подсчета попыток.
    /// </summary>
    public abstract class GuessTheNumberGameBase
    {
        private readonly IGameSettings _settings;
        private readonly IRandomNumberGenerator _randomNumberGenerator;
        private readonly IConsoleUserInput _userInput;
        private readonly IGameOutput _output;

        private int _targetNumber;
        private int _attemptUsed;

        public GuessTheNumberGameBase(
            IGameSettings settings,
            IRandomNumberGenerator randomNumberGenerator,
            IConsoleUserInput userInput,
            IGameOutput output)
        {
            _settings = settings;
            _randomNumberGenerator = randomNumberGenerator;
            _userInput = userInput;
            _output = output;
        }

        public void StartGame()
        {
            _targetNumber = _randomNumberGenerator.GenerateNumber(_settings.MinNumber, _settings.MaxNumber);
            _attemptUsed = 0;

            bool isWin = false;

            while (true)
            {
                _output.DisplayMessage($"\nПопытка {_attemptUsed} из {_settings.MaxAttempts}: ");

                int guess = _userInput.GetNumberInput();
                _attemptUsed++;

                if (guess == _targetNumber)
                {
                    isWin = true;
                    break;
                }
                if (_attemptUsed >= _settings.MaxAttempts)
                {
                    break;
                }

                OnWrongGuess(guess, _targetNumber);
            }
            _output.DisplayGameResult(isWin, _targetNumber, _attemptUsed);
        }

        protected abstract void OnWrongGuess(int guess, int targetNumber);
    }
}
