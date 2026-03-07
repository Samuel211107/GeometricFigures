using System;
using System.Collections.Generic;
using System.Text;

namespace Geometry
{
    public class Triangle : Rectangle
    {

        //Fields
        private double _c;
        private double _h;

        public Triangle(string name, double a, double b, double c, double h) : base(name, a, b)
        {
            H = h;
            C = c;
        }

        //Properties
        public double C
        {
            get
            {
                return _c;
            }
            set
            {
                _c = ValidateC(value);
            }
        }
        //Methods
        public double H
        {
            get
            { 
                return _h;
            }
            set
            {
                _h = ValidateH(value);
            }
        }

        private double ValidateH(double value)
        {
            if (value <= 0)
            {
                throw new ArgumentException("La altura debe ser mayor que 0");
            }
            return value;
        }

        private double ValidateC(double value)
        {
            if (value <= 0)
            {
                throw new ArgumentException("El lado C debe ser mayor que 0");
            }
            return value;
        }

        public override double GetArea()
        {
            double area = (B * H) / 2;
            return area;
        }

        public override double GetPerimeter()
        {
            double perimeter = A + B + C;
            return perimeter;
        }
    }
}
