using System;

namespace UtilityLibraries
{
    public class CruiseLiner : Ship
    {
        public int OccupiedSeats { get; set; }
        public int FreeSeats { get; set; }

        public CruiseLiner(string name, string homePort, double displacement, string captainName,
                           int crewCount, DateTime launchDate, double enginePower,
                           int occupiedSeats, int freeSeats)
            : base(name, "Круїзний лайнер", homePort, displacement, captainName, crewCount, launchDate, enginePower)
        {
            OccupiedSeats = occupiedSeats;
            FreeSeats = freeSeats;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $"\nЗайнято місць: {OccupiedSeats}\nВільних місць: {FreeSeats}";
        }
    }
}