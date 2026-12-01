using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppKollok2
{
    public class CarFleet
    {
        public string Name { get; set; }
        public List<Car> Cars { get; set; }

        public CarFleet(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название автопарка не может быть пустым.");

            Name = name;
            Cars = new List<Car>();
        }

        public void AddCar(Car car)
        {
            if (car == null)
                throw new ArgumentNullException(nameof(car), "Автомобиль не может быть null.");

            Cars.Add(car);
        }

        public override string ToString()
        {
            string result = $"Автопарк: {Name}\n";

            for (int i = 0; i < Cars.Count; i++)
            {
                result += $"{i + 1}. {Cars[i]}";

                if (i < Cars.Count - 1)
                    result += "\n";
            }

            return result;
        }

        public int Count(Func<Car, bool> filter)
        {
            int count = 0;

            foreach (Car car in Cars)
            {
                if (filter(car))
                    count++;
            }

            return count;
        }

        public void Sort()
        {
            Cars.Sort();
        }

        public void Sort(Comparison<Car> comparison)
        {
            if (comparison == null)
                throw new ArgumentNullException(nameof(comparison));

            Cars.Sort(comparison);
        }

        public void Sort(IComparer<Car> comparer)
        {
            if (comparer == null)
                throw new ArgumentNullException(nameof(comparer));

            Cars.Sort(comparer);
        }



    }

}
