using System;

namespace Geometry
{
    public class Rectangle : Square
    {
        public double B { get; set; }

        public Rectangle(string name, double a, double b) : base(name, a)
        {
            B = b;
        }

        public override double GetArea() => A * B; 
        public override double GetPerimeter() => 2 * (A + B);

        private void Validate()
        {
            if (A <= 0 || B <= 0) throw new ArgumentException("Los lados deben ser positivos.");
        }
    }
}
