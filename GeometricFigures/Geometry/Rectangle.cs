using System;
using System.Collections.Generic;
using System.Text;

namespace Geometry
{
    public class Rectangle : Square
    {
        //fields
        private double _b;

        public Rectangle(string name, double a, double b) : base(name, a)
        {
            B = b;
        }

        //properties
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

        //methods
        public override double GetArea()
        {
            double area = A * B;
            return area;
        }

        public override double GetPerimeter()
        {
            double perimeter = 2 * (A + B);
            return perimeter;
        }

        private double ValidateB(double value)
        {
            if (value <= 0)
            {
                throw new ArgumentException("El lado b debe ser mayor que 0");
            }
            return value;
        }
    }
}
