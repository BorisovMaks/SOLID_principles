namespace SOLID_principles.Interfaces
{
    /// <summary>
    /// Принцип разделения интерфейсов (ISP). Интерфейс для генерации случайных чисел.
    /// Принцип инверсии зависимостей (DIP). Игра зависит от абстракции генерации, а не от System.Random,
    /// что позволяет подменять генератор на другой.
    /// </summary>
    public interface IRandomNumberGenerator
    {
        int GenerateNumber(int min, int max);
    }
}