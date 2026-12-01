using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppKollok2
{
    public enum BodyType
    {
        Sedan,
        StationWagon,
        Hatchback,
        Limousine,
        SUV
    }

    public class Car : IComparable<Car>
    {
        private static int nextLetterIndex = 0;
        public string Brand { get; set; }
        public int MaxSpeed { get; set; }
        public int EnginePower { get; set; }
        public BodyType BodyType { get; set; }

        public Car()
        {
            char letter = (char)('A' + (nextLetterIndex % 26));
            nextLetterIndex++;

            Brand = letter.ToString();
            MaxSpeed = 180;
            EnginePower = 120;
            BodyType = BodyType.Sedan;
        }

        public Car(string brand, int maxSpeed, int enginePower, BodyType bodyType)
        {
            if (string.IsNullOrWhiteSpace(brand))
                throw new ArgumentException("Марка автомобиля не может быть пустой.");
            if (maxSpeed <= 0)
                throw new ArgumentException("Максимальная скорость должна быть положительной.");
            if (enginePower <= 0)
                throw new ArgumentException("Мощность двигателя должна быть положительной.");

            Brand = brand;
            MaxSpeed = maxSpeed;
            EnginePower = enginePower;
            BodyType = bodyType;
        }

        public void Upgrade()
        {
            MaxSpeed = (int)Math.Round(MaxSpeed * 1.10);
            EnginePower = (int)Math.Round(EnginePower * 1.15);
        }

        public override string ToString()
        {
            return $"Марка: {Brand}, Кузов: {BodyType}, Макс. скорость: {MaxSpeed} км/ч, Мощность: {EnginePower} л.с.";
        }

        private int GetBodyOrder(BodyType body)
        {
            switch (body)
            {
                case BodyType.Sedan: return 1;
                case BodyType.Hatchback: return 2;
                case BodyType.StationWagon: return 3;
                case BodyType.SUV: return 4;
                case BodyType.Limousine: return 5;
                default: return 6;
            }
        }

        public int CompareTo(Car other)
        {
            if (other == null) return 1;

            int bodyCompare = GetBodyOrder(this.BodyType).CompareTo(GetBodyOrder(other.BodyType));
            if (bodyCompare != 0)
                return bodyCompare;

            int powerCompare = this.EnginePower.CompareTo(other.EnginePower);
            if (powerCompare != 0)
                return powerCompare;

            return string.Compare(this.Brand, other.Brand, StringComparison.Ordinal);
        }
    }
}
