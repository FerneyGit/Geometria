using System;

namespace Geometry
{
    public class Square : GeometricFigure
    {
        public double A { get; set; }

        public Square(string name, double a) : base(name)
        {
            A = a;
        }

        public override double GetArea() => A * A; 
        public override double GetPerimeter() => 4 * A;

        private void ValidateA()
        {
            if (A <= 0) throw new ArgumentException("El lado debe ser positivo.");
        }
    }
}
