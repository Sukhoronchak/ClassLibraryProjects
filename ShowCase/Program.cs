using System;
using UtilityLibraries;

class Program
{
    private static int row = 0;

    static void Main(string[] args)
    {
        // Налаштування кодування для коректного відображення української мови в консолі
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== ДЕМОНСТРАЦІЯ СИСТЕМИ ОБЛІКУ КОРАБЛІВ (Варіант 6) ===");
        Console.WriteLine();

        // Створення об'єктів (ініціалізація через конструктори)
        CargoShip dryCargo = new CargoShip("Mriya-1", "Одеса", 50000, "Петренко І.М.", 24, new DateTime(2022, 5, 14), 15000, "Зерно", 42000);
        CruiseLiner liner = new CruiseLiner("Titan-2", "Чорноморськ", 85000, "Сухорончак Ю.П.", 120, new DateTime(2025, 8, 24), 35000, 1200, 350);

        // Зміна швидкості кораблів за допомогою методу ChangeSpeed
        dryCargo.ChangeSpeed(12.5); // Розігнали вантажне судно
        liner.ChangeSpeed(22.0);    // Розігнали лайнер
        liner.ChangeSpeed(-4.0);    // Трохи сповільнили лайнер

        // Виведення повної інформації на екран
        Console.WriteLine(dryCargo.GetInfo());
        Console.WriteLine(new string('-', 50));
        Console.WriteLine(liner.GetInfo());
        Console.WriteLine(new string('=', 50));

        Console.WriteLine("\nНатисніть будь-яку клавішу, щоб завершити роботу програми...");
        Console.ReadKey();
    }
}