using System;
using System.Collections.Generic;
using System.Text;

namespace Geometry
{
    public class Rhombus : Square
    {

        //fields
        private double _d1;
        private double _d2;

        public Rhombus(string name, double a, double d1, double d2) : base(name, a)
        {
            D1 = d1;
            D2 = d2;
        }

        //properties
        public double D1
        {
            get
            {
                return _d1;
            }
            set
            {
                _d1 = ValidateD1(value);
            }
        }

        public double D2
        {
            get
            {
                return _d2;
            }
            set
            {
                _d2 = ValidateD2(value);
            }
        }

        //Methods
        public override double GetArea()
        {
            double area = (D1 * D2) / 2;
            return area;
        }

        public override double GetPerimeter()
        {
            double perimeter = 4 * A;
            return perimeter;
        }

        private double ValidateD1(double value)
        {
            if (value <= 0)
            {
                throw new ArgumentException("La diagonal uno debe ser mayor que 0");
            }

            return value;
        }

        private double ValidateD2(double value)
        {
            if (value <= 0)
            {
                throw new ArgumentException("La diagonal dos debe ser mayor que 0");
            }

            return value;
        }
    }
}
