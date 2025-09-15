using System;

namespace Geometry
{
    public class Rhombus : Square
    {
        public double D1 { get; set; }
        public double D2 { get; set; }

        public Rhombus(string name, double a, double d1, double d2) : base(name, a)
        {
            D1 = d1;
            D2 = d2;
        }

        public override double GetArea() => (D1 * D2) / 2; 
        public override double GetPerimeter() => 4 * A;

        private void ValidateD1()
        {
            if (D1 <= 0) throw new ArgumentException("D1 debe ser positivo.");
        }

        private void ValidateD2()
        {
            if (D2 <= 0) throw new ArgumentException("D2 debe ser positivo.");
        }
    }
}
