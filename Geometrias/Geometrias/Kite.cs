using System;

namespace Geometry
{
    public class Kite : Rhombus
    {
        public double B { get; set; }

        public Kite(string name, double a, double b, double d1, double d2) : base(name, a, d1, d2)
        {
            B = b;
        }

        public override double GetPerimeter() => 2 * A + 2 * B; 

        private void Validate()
        {
            if (A <= 0 || B <= 0 || D1 <= 0 || D2 <= 0)
                throw new ArgumentException("Lados y diagonales deben ser positivos.");
        }
    }
}
