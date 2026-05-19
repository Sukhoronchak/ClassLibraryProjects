using System;

namespace UtilityLibraries
{
    public class Ship
    {
        // Властивості
        public string Name { get; set; }
        public string Type { get; set; }
        public string HomePort { get; set; }
        public double Displacement { get; set; } // Водотоннажність
        public string CaptainName { get; set; }
        public int CrewCount { get; set; }
        public DateTime LaunchDate { get; set; }
        public double EnginePower { get; set; } // Потужність двигуна
        public double CurrentSpeed { get; protected set; } // Поточна швидкість

        // Конструктор
        public Ship(string name, string type, string homePort, double displacement,
                    string captainName, int crewCount, DateTime launchDate, double enginePower)
        {
            Name = name;
            Type = type;
            HomePort = homePort;
            Displacement = displacement;
            CaptainName = captainName;
            CrewCount = crewCount;
            LaunchDate = launchDate;
            EnginePower = enginePower;
            CurrentSpeed = 0.0;
        }

        // Метод зміни швидкості
        public void ChangeSpeed(double amount)
        {
            CurrentSpeed += amount;
            if (CurrentSpeed < 0) CurrentSpeed = 0;
        }

        // Метод для отримання інформації
        public virtual string GetInfo()
        {
            return $"Назва: {Name}\n" +
                   $"Тип: {Type}\n" +
                   $"Порт приписки: {HomePort}\n" +
                   $"Водотоннажність: {Displacement} т\n" +
                   $"Капітан: {CaptainName}\n" +
                   $"Екіпаж: {CrewCount} чол.\n" +
                   $"Дата спуску: {LaunchDate.ToShortDateString()}\n" +
                   $"Потужність двигуна: {EnginePower} к.с.\n" +
                   $"Поточна швидкість: {CurrentSpeed} вузлів";
        }
    }
}