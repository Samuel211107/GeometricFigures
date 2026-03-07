using System;
using System.Collections.Generic;
using System.Text;

namespace Geometry
{
    public class Kite : Rhombus
    {
        //Fields
        private double _b;

        public Kite(string name, double a, double d1, double d2, double b) : base(name, a, d1, d2)
        {
            B = b;
        }

        //Properties
        public double B
        {
            get
            {
                return _b;
            }
            set
            {
                _b = ValidateB(value);
            }
        }

        //Methods
        private double ValidateB(double value)
        {
            if (value <= 0)
            {
                throw new ArgumentException("El lado b debe ser mayor que 0");
            }
            return value;
        }

        public override double GetArea()
        {
            double area = (D1 * D2) / 2;
            return area;
        }

        public override double GetPerimeter()
        {
            double perimeter = 2 * (A + B);
            return perimeter;
        }
    }
}
