using SOLID_principles.Interfaces;

namespace SOLID_principles.Infrastructure
{
    /// <summary>
    /// Принцип единой ответственности (SRP).
    /// Отвечает только за генерацию случайных чисел
    /// </summary>
    public class RandomNumberGenerator : IRandomNumberGenerator
    {
        private readonly Random _random;
        public RandomNumberGenerator()
        {
            _random = new Random();
        }

        public int GenerateNumber(int min, int max)
        {
            return _random.Next(min, max + 1);
        }
    }
}
