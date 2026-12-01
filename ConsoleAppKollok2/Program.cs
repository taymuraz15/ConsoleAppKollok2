using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppKollok2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 1. ПРОВЕРКА СОЗДАНИЯ, UPGRADE И ИСКЛЮЧЕНИЙ ===");
            Car carA = new Car();
            Car carB = new Car();
            Car toyota = new Car("Toyota", 200, 150, BodyType.SUV);
            Car bmw = new Car("BMW", 240, 180, BodyType.Sedan);
            Car audi = new Car("Audi", 220, 170, BodyType.Hatchback);
            Car mercedes = new Car("Mercedes", 260, 200, BodyType.Sedan);
            Car volvo = new Car("Volvo", 190, 160, BodyType.StationWagon);

            Console.WriteLine(carA);
            Console.WriteLine(carB);
            bmw.Upgrade();
            Console.WriteLine("После Upgrade: " + bmw);

            // Проверка исключений (должны пойматься в catch)
            try
            {
                Car badSpeed = new Car("Toyota", -100, 150, BodyType.SUV);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Исключение (скорость) поймано: " + ex.Message);
            }

            try
            {
                Car badBrand = new Car("", 200, 150, BodyType.Hatchback);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Исключение (марка) поймано: " + ex.Message);
            }

            CarFleet fleet = new CarFleet("Городской автопарк");
            fleet.AddCar(carB);
            fleet.AddCar(toyota);
            fleet.AddCar(bmw);
            fleet.AddCar(carA);
            fleet.AddCar(audi);
            fleet.AddCar(mercedes);
            fleet.AddCar(volvo);

            Console.WriteLine("\n=== 2. ПРОВЕРКА COUNT (ДЕЛЕГАТЫ) ===");
            Console.WriteLine("Марка Toyota: " + fleet.Count(x => x.Brand == "Toyota"));
            Console.WriteLine("Кузов SUV: " + fleet.Count(x => x.BodyType == BodyType.SUV));
            Console.WriteLine("Скорость > 200: " + fleet.Count(x => x.MaxSpeed > 200));
            Console.WriteLine("Содержит 'BM': " + fleet.Count(x => x.Brand.Contains("BM")));

            Console.WriteLine("\n=== 3. ПРОВЕРКА SORT С ДЕЛЕГАТОМ (по скорости убыв.) ===");
            fleet.Sort((x, y) => y.MaxSpeed.CompareTo(x.MaxSpeed));
            Console.WriteLine(fleet);

            Console.WriteLine("\n=== 4. ПРОВЕРКА IComparable<Car> (Sort без параметров) ===");
            fleet.Sort();
            Console.WriteLine(fleet);

            Console.WriteLine("\n=== 5. ПРОВЕРКА IComparer<Car> (4 компаратора) ===");
            Console.WriteLine("-- BrandComparer --");
            fleet.Sort(new BrandComparer());
            Console.WriteLine(fleet);

            Console.WriteLine("-- BodyTypeComparer --");
            fleet.Sort(new BodyTypeComparer());
            Console.WriteLine(fleet);

            Console.WriteLine("-- PowerComparer --");
            fleet.Sort(new PowerComparer());
            Console.WriteLine(fleet);

            Console.WriteLine("-- SpeedComparer --");
            fleet.Sort(new SpeedComparer());
            Console.WriteLine(fleet);
        }
    }
}
