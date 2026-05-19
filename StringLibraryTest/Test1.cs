using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using UtilityLibraries;

namespace StringLibraryTest
{
    [TestClass]
    public class ShipTests
    {
        [TestMethod]
        public void TestShipSpeedInitialization()
        {
            // Перевірка, що при створенні корабля його початкова швидкість дорівнює 0.0
            Ship testShip = new Ship("Тест", "Вантажний", "Київ", 1000, "Капітан", 10, DateTime.Now, 500);
            Assert.AreEqual(0.0, testShip.CurrentSpeed, "Початкова швидкість має бути 0");
        }

        [TestMethod]
        public void TestShipChangeSpeedPositive()
        {
            // Перевірка прискорення: додаємо 15.5 вузлів
            Ship testShip = new Ship("Тест", "Вантажний", "Київ", 1000, "Капітан", 10, DateTime.Now, 500);
            testShip.ChangeSpeed(15.5);
            Assert.AreEqual(15.5, testShip.CurrentSpeed, "Швидкість повинна збільшитись до 15.5");
        }

        [TestMethod]
        public void TestShipSpeedCannotBeNegative()
        {
            // Перевірка інкапсуляції: швидкість не повинна ставати меншою за 0
            Ship testShip = new Ship("Тест", "Вантажний", "Київ", 1000, "Капітан", 10, DateTime.Now, 500);
            testShip.ChangeSpeed(10);
            testShip.ChangeSpeed(-25); // Спроба зменшити швидкість нижче нуля
            Assert.AreEqual(0.0, testShip.CurrentSpeed, "Швидкість корабля не може бути меншою за 0");
        }
    }
}