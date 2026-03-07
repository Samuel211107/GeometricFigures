using System;
using System.Collections.Generic;
using System.Text;

namespace Geometry
{
    public class Square : GeometryFigure
    {
        //fields
        private double _a;

        public Square(string name, double a) : base(name)
        {
            A = a;
        }

        //properties
        public double A
        {
            get { return _a; }
            set { _a = ValidateA(value); }
        }

        //methods
        private double ValidateA(double value)
        {
            if (value <= 0)
            {
                throw new ArgumentException("El lado debe ser mayor que 0.");
            }
            return value;
        }

        public override double GetArea()
        {
            double area = A * A;
            return area;
        }

        public override double GetPerimeter()
        {
            double perimeter = 4 * A;
            return perimeter;
        }
    }    
}

