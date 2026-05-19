using System;

namespace UtilityLibraries
{
    public class CargoShip : Ship
    {
        public string CargoType { get; set; }
        public double CargoCapacity { get; set; }

        public CargoShip(string name, string homePort, double displacement, string captainName,
                         int crewCount, DateTime launchDate, double enginePower,
                         string cargoType, double cargoCapacity)
            : base(name, "Вантажний", homePort, displacement, captainName, crewCount, launchDate, enginePower)
        {
            CargoType = cargoType;
            CargoCapacity = cargoCapacity;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $"\nТип вантажу: {CargoType}\nВантажомісткість: {CargoCapacity} т";
        }
    }
}