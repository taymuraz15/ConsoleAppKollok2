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
            Car carA = new Car();
            Car carB = new Car();
            Car toyota = new Car("Toyota", 200, 150, BodyType.SUV);
            Car bmw = new Car("BMW", 240, 180, BodyType.Sedan);

            Console.WriteLine(carA);
            Console.WriteLine(carB);
            Console.WriteLine(toyota);
            Console.WriteLine(bmw);

            bmw.Upgrade();
            Console.WriteLine(bmw);

            CarFleet fleet = new CarFleet("Городской таксопарк");
            fleet.AddCar(carA);
            fleet.AddCar(carB);
            fleet.AddCar(toyota);
            fleet.AddCar(bmw);
            Console.WriteLine(fleet);
        }
    }
}
