using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppKollok2
{
    public class BrandComparer : IComparer<Car>
    {
        public int Compare(Car x, Car y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;

            return string.Compare(x.Brand, y.Brand, StringComparison.Ordinal);
        }
    }
    public class BodyTypeComparer : IComparer<Car>
    {
        public int Compare(Car x, Car y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;

            int bodyCompare = x.BodyType.CompareTo(y.BodyType);
            if (bodyCompare != 0)
                return bodyCompare;

            return string.Compare(x.Brand, y.Brand, StringComparison.Ordinal);
        }
    }

    public class PowerComparer : IComparer<Car>
    {
        public int Compare(Car x, Car y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;

            int powerCompare = y.EnginePower.CompareTo(x.EnginePower);
            if (powerCompare != 0)
                return powerCompare;

            int speedCompare = x.MaxSpeed.CompareTo(y.MaxSpeed);
            if (speedCompare != 0)
                return speedCompare;

            return string.Compare(x.Brand, y.Brand, StringComparison.Ordinal);
        }
    }

    public class SpeedComparer : IComparer<Car>
    {
        public int Compare(Car x, Car y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;

            int bodyCompare = x.BodyType.CompareTo(y.BodyType);
            if (bodyCompare != 0)
                return bodyCompare;

            int speedCompare = y.MaxSpeed.CompareTo(x.MaxSpeed);
            if (speedCompare != 0)
                return speedCompare;

            return y.EnginePower.CompareTo(x.EnginePower);
        }
    }
}
