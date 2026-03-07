using System;
using System.Collections.Generic;
using System.Text;

namespace Geometry
{
    public class Trapeze : Triangle
    {
        //Fields
        private double _d;

        public Trapeze(string name, double a, double b, double c, double d, double h) : base(name, a, b, c, h)
        {
            D = d;
        }

        //Properties
        public double D
        {
            get
            {
                return _d;
            }
            set
            {
                _d = ValidateD(value);
            }
        }

        //Methods
        private double ValidateD(double value)
        {
            if (value <= 0)
            {
                throw new ArgumentException("El lado D debe ser mayor que 0");
            }
            return value;
        }

        public override double GetArea()
        {
            double area = (B + D) * H / 2;
            return area;
        }
        
        public override double GetPerimeter()
        {
            double perimeter = A + B + C + D;
            return perimeter;
        }
    }
}
